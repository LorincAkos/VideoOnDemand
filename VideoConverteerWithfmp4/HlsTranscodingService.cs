using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using VideoConverteerWithfmp4.Models;

namespace VideoConverteerWithfmp4
{
    /// <summary>
    /// Handles media inspection and HLS generation.
    ///
    /// Responsibilities:
    ///
    /// 1. Run ffprobe on source files.
    /// 2. Detect video resolution and embedded audio streams.
    /// 3. Select suitable ABR video renditions.
    /// 4. Convert video into video-only HLS/fMP4 renditions.
    /// 5. Convert every audio track independently.
    /// 6. Allow new audio tracks to be added later.
    /// 7. Build the HLS master playlist.
    /// 8. Persist package metadata.
    ///
    /// Video and audio are intentionally kept independent.
    /// This means new audio languages can be added without
    /// transcoding the video again.
    /// </summary>
    public sealed class HlsTranscodingService
    {
        private const int SegmentDurationSeconds = 6;

        private const int AudioBitrateKbps = 128;

        private readonly string _ffmpegPath;
        private readonly string _ffprobePath;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        /// <summary>
        /// Rendition ladder used by the application.
        ///
        /// A source is never intentionally upscaled.
        ///
        /// 1080p source:
        ///     1080p + 720p + 480p
        ///
        /// 720p source:
        ///     720p + 480p
        ///
        /// 480p source:
        ///     480p
        /// </summary>
        private static readonly VideoRendition[] RenditionLadder =
        [
            new(
            Name: "1080p",
            Width: 1920,
            Height: 1080,
            BitrateKbps: 5000,
            MaxRateKbps: 5350,
            BufferSizeKbps: 7500),

        new(
            Name: "720p",
            Width: 1280,
            Height: 720,
            BitrateKbps: 2800,
            MaxRateKbps: 2996,
            BufferSizeKbps: 4200),

        new(
            Name: "480p",
            Width: 854,
            Height: 480,
            BitrateKbps: 1400,
            MaxRateKbps: 1498,
            BufferSizeKbps: 2100)
        ];

        public HlsTranscodingService(
            string ffmpegPath,
            string ffprobePath)
        {
            _ffmpegPath = ffmpegPath;
            _ffprobePath = ffprobePath;
        }

        // ============================================================
        // PROBING
        // ============================================================

        /// <summary>
        /// Inspects a media file with ffprobe.
        ///
        /// No transcoding is performed here.
        ///
        /// The returned information can be sent to Angular so that
        /// the administrator can verify detected audio languages.
        /// </summary>
        public async Task<MediaMetadata> ProbeMediaAsync(
            string inputFile,
            CancellationToken cancellationToken = default)
        {
            ValidateInputFile(inputFile);

            ProcessStartInfo startInfo =
                CreateProcessStartInfo(_ffprobePath);

            /*
             * Ask ffprobe only for fields required by our application.
             *
             * stream_tags=language,title
             *
             * reads metadata such as:
             *
             * language = eng
             * title    = English 5.1
             *
             * ffprobe DOES NOT detect spoken language.
             * It only reads metadata contained in the file.
             */
            AddArguments(
                startInfo,
                "-v", "error",

                "-show_entries",
                "stream=index,codec_type,codec_name,width,height," +
                "avg_frame_rate,sample_rate,channels,channel_layout,duration:" +
                "stream_tags=language,title:" +
                "format=duration",

                "-of", "json",

                inputFile);

            ProcessResult result =
                await RunProcessAsync(
                    startInfo,
                    cancellationToken);

            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    "ffprobe failed:" +
                    Environment.NewLine +
                    result.StandardError);
            }

            FfProbeResult probe =
                JsonSerializer.Deserialize<FfProbeResult>(
                    result.StandardOutput,
                    _jsonOptions)
                ?? throw new InvalidOperationException(
                    "ffprobe returned invalid JSON.");

            TimeSpan formatDuration =
                ParseDuration(probe.Format?.Duration);

            // --------------------------------------------------------
            // VIDEO
            // --------------------------------------------------------

            FfProbeStream? rawVideo =
                probe.Streams.FirstOrDefault(
                    stream =>
                        string.Equals(
                            stream.CodecType,
                            "video",
                            StringComparison.OrdinalIgnoreCase));

            VideoSourceMetadata? video = null;

            if (rawVideo?.Width is not null &&
                rawVideo.Height is not null)
            {
                video = new VideoSourceMetadata(
                    StreamIndex: rawVideo.Index,

                    Width:
                        rawVideo.Width.Value,

                    Height:
                        rawVideo.Height.Value,

                    FrameRate:
                        ParseFrameRate(
                            rawVideo.AverageFrameRate),

                    Duration:
                        ResolveDuration(
                            rawVideo.Duration,
                            formatDuration));
            }

            // --------------------------------------------------------
            // AUDIO
            // --------------------------------------------------------

            List<AudioSourceMetadata> audioTracks =
                probe.Streams
                    .Where(
                        stream =>
                            string.Equals(
                                stream.CodecType,
                                "audio",
                                StringComparison.OrdinalIgnoreCase))
                    .Select(
                        (stream, position) =>
                        {
                            string? rawLanguage =
                                GetOptionalTag(
                                    stream.Tags,
                                    "language");

                            bool languageWasDetected =
                                !string.IsNullOrWhiteSpace(
                                    rawLanguage);

                            string language =
                                languageWasDetected
                                    ? NormalizeLanguageCode(
                                        rawLanguage!)
                                    : "und";

                            string fallbackName =
                                languageWasDetected
                                    ? GetLanguageDisplayName(
                                        language)
                                    : $"Audio {position + 1}";

                            string name =
                                GetTag(
                                    stream.Tags,
                                    "title",
                                    fallbackName);

                            return new AudioSourceMetadata(
                                StreamIndex:
                                    stream.Index,

                                Codec:
                                    stream.CodecName
                                    ?? "unknown",

                                Name:
                                    name,

                                Language:
                                    language,

                                Channels:
                                    stream.Channels ?? 2,

                                SampleRate:
                                    ParseInteger(
                                        stream.SampleRate,
                                        48_000),

                                Duration:
                                    ResolveDuration(
                                        stream.Duration,
                                        formatDuration),

                                LanguageWasDetected:
                                    languageWasDetected);
                        })
                    .ToList();

            return new MediaMetadata(
                Video: video,
                AudioTracks: audioTracks,
                Duration: formatDuration);
        }

        // ============================================================
        // INITIAL MOVIE CONVERSION
        // ============================================================

        /// <summary>
        /// Creates a complete HLS package for a newly uploaded movie.
        ///
        /// Flow:
        ///
        /// 1. ffprobe source
        /// 2. validate administrator audio selections
        /// 3. select suitable video resolutions
        /// 4. create video-only HLS renditions
        /// 5. create independent audio HLS renditions
        /// 6. create package metadata
        /// 7. create master.m3u8
        ///
        /// Audio selections normally come from the Angular admin page.
        /// </summary>
        public async Task<MovieHlsMetadata> CreateMoviePackageAsync(
            string inputFile,
            string outputDirectory,
            IReadOnlyList<AudioTrackSelectionDto>? audioSelections = null,
            CancellationToken cancellationToken = default)
        {
            ValidateInputFile(inputFile);

            Directory.CreateDirectory(outputDirectory);

            // Inspect source again on backend.
            // Never trust stream indexes received from frontend blindly.
            MediaMetadata source =
                await ProbeMediaAsync(
                    inputFile,
                    cancellationToken);

            if (source.Video is null)
            {
                throw new InvalidOperationException(
                    "Input does not contain a usable video stream.");
            }

            IReadOnlyList<AudioTrackSelectionDto> selections =
                ResolveAudioSelections(
                    source.AudioTracks,
                    audioSelections);

            IReadOnlyList<VideoRendition> renditions =
                SelectRenditions(source.Video);

            // --------------------------------------------------------
            // VIDEO
            // --------------------------------------------------------

            await CreateVideoRenditionsAsync(
                inputFile,
                outputDirectory,
                source.Video,
                renditions,
                cancellationToken);

            var package =
                new MovieHlsMetadata
                {
                    VideoVariants =
                        renditions
                            .Select(
                                CreateVideoVariantMetadata)
                            .ToList()
                };

            // --------------------------------------------------------
            // AUDIO
            // --------------------------------------------------------

            foreach (
                AudioTrackSelectionDto selection
                in selections)
            {
                AudioSourceMetadata sourceAudio =
                    source.AudioTracks.First(
                        audio =>
                            audio.StreamIndex ==
                            selection.StreamIndex);

                string audioId =
                    CreateUniqueAudioId(
                        package,
                        selection.Language,
                        selection.Name);

                HlsAudioTrack track =
                    await ConvertAudioTrackAsync(
                        inputFile:
                            inputFile,

                        movieOutputDirectory:
                            outputDirectory,

                        inputStreamIndex:
                            selection.StreamIndex,

                        audioId:
                            audioId,

                        displayName:
                            selection.Name,

                        language:
                            selection.Language,

                        channels:
                            sourceAudio.Channels,

                        isDefault:
                            selection.IsDefault,

                        delay:
                            null,

                        trimStart:
                            null,

                        cancellationToken:
                            cancellationToken);

                package.AudioTracks.Add(track);
            }

            EnsureExactlyOneDefaultAudioTrack(
                package);

            await SavePackageMetadataAsync(
                outputDirectory,
                package,
                cancellationToken);

            await RebuildMasterPlaylistAsync(
                outputDirectory,
                package,
                cancellationToken);

            return package;
        }

        // ============================================================
        // VIDEO TRANSCODING
        // ============================================================

        /// <summary>
        /// Creates all video renditions in a single FFmpeg process.
        ///
        /// Audio is deliberately excluded with -an.
        ///
        /// Example:
        ///
        /// 1920x1080 source
        ///      ↓
        /// split=3
        ///      ↓
        /// 1080p
        /// 720p
        /// 480p
        ///
        /// Each output becomes an independent HLS/fMP4 playlist.
        /// </summary>
        private async Task CreateVideoRenditionsAsync(
            string inputFile,
            string outputDirectory,
            VideoSourceMetadata source,
            IReadOnlyList<VideoRendition> renditions,
            CancellationToken cancellationToken)
        {
            string videoDirectory =
                Path.Combine(
                    outputDirectory,
                    "video");

            Directory.CreateDirectory(
                videoDirectory);

            foreach (
                VideoRendition rendition
                in renditions)
            {
                Directory.CreateDirectory(
                    Path.Combine(
                        videoDirectory,
                        rendition.Name));
            }

            ProcessStartInfo startInfo =
                CreateProcessStartInfo(
                    _ffmpegPath);
            startInfo.WorkingDirectory =
            videoDirectory;

            AddArguments(
                startInfo,
                "-y",
                "-i",
                inputFile);

            // Create the scaling graph dynamically.
            string filter =
                BuildVideoFilterComplex(
                    source.StreamIndex,
                    renditions);

            AddArguments(
                startInfo,
                "-filter_complex",
                filter);

            // Map generated video outputs.
            for (
                int i = 0;
                i < renditions.Count;
                i++)
            {
                AddArguments(
                    startInfo,
                    "-map",
                    $"[video{i}]");
            }

            // Configure each video encoder independently.
            for (
                int i = 0;
                i < renditions.Count;
                i++)
            {
                VideoRendition rendition =
                    renditions[i];

                AddArguments(
                    startInfo,

                    $"-c:v:{i}",
                    "libx264",

                    $"-preset:v:{i}",
                    "veryfast",

                    $"-profile:v:{i}",
                    "high",

                    $"-level:v:{i}",
                    "4.1",

                    $"-pix_fmt:v:{i}",
                    "yuv420p",

                    $"-b:v:{i}",
                    $"{rendition.BitrateKbps}k",

                    $"-maxrate:v:{i}",
                    $"{rendition.MaxRateKbps}k",

                    $"-bufsize:v:{i}",
                    $"{rendition.BufferSizeKbps}k",

                    $"-sc_threshold:v:{i}",
                    "0",

                    /*
                     * Force a keyframe at every HLS
                     * segment boundary.
                     */
                    $"-force_key_frames:v:{i}",
                    $"expr:gte(t,n_forced*{SegmentDurationSeconds})");
            }

            /*
             * name:1080p causes %v to expand
             * to a meaningful variant name.
             */
            string variantMap =
                string.Join(
                    ' ',
                    renditions.Select(
                        (rendition, index) =>
                            $"v:{index},name:{rendition.Name}"));

            AddArguments(
                startInfo,

                /*
                 * Explicitly disable audio.
                 */
                "-an",

                "-var_stream_map",
                variantMap,

                "-f",
                "hls",

                "-hls_time",
                SegmentDurationSeconds.ToString(
                    CultureInfo.InvariantCulture),

                /*
                 * Movie = VOD.
                 * HLS playlist gets #EXT-X-ENDLIST.
                 */
                "-hls_playlist_type",
                "vod",

                /*
                 * Use fragmented MP4 instead of MPEG-TS.
                 */
                "-hls_segment_type",
                "fmp4",

                /*
                 * Signal independently decodable segments.
                 */
                "-hls_flags",
                "independent_segments",

                "-hls_fmp4_init_filename",
                "init_%v.mp4",

                /*
                 * %v expands to:
                 *
                 * 1080p
                 * 720p
                 * 480p
                 */
                "-hls_segment_filename",
                "%v/segment_%05d.m4s",

                /*
                 * Output media playlists.
                 */
                "%v/index.m3u8");

            ProcessResult result =
                await RunProcessAsync(
                    startInfo,
                    cancellationToken);

            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    "Video transcoding failed:" +
                    Environment.NewLine +
                    result.StandardError);
            }
        }

        // ============================================================
        // VIDEO FILTER
        // ============================================================

        /// <summary>
        /// Creates FFmpeg filter_complex dynamically.
        ///
        /// For 3 resolutions:
        ///
        /// [input]split=3[a][b][c]
        ///
        /// [a]scale... [video0]
        /// [b]scale... [video1]
        /// [c]scale... [video2]
        ///
        /// force_original_aspect_ratio prevents stretching.
        /// pad ensures exact HLS dimensions.
        /// </summary>
        private static string BuildVideoFilterComplex(
            int videoStreamIndex,
            IReadOnlyList<VideoRendition> renditions)
        {
            var builder =
                new StringBuilder();

            builder.Append(
                $"[0:{videoStreamIndex}]");

            builder.Append(
                $"split={renditions.Count}");

            for (
                int i = 0;
                i < renditions.Count;
                i++)
            {
                builder.Append(
                    $"[source{i}]");
            }

            builder.Append(';');

            for (
                int i = 0;
                i < renditions.Count;
                i++)
            {
                VideoRendition rendition =
                    renditions[i];

                builder.Append(
                    $"[source{i}]");

                builder.Append(
                    $"scale=" +
                    $"{rendition.Width}:" +
                    $"{rendition.Height}:" +
                    "force_original_aspect_ratio=decrease,");

                builder.Append(
                    $"pad=" +
                    $"{rendition.Width}:" +
                    $"{rendition.Height}:" +
                    "(ow-iw)/2:" +
                    "(oh-ih)/2,");

                builder.Append(
                    "setsar=1");

                builder.Append(
                    $"[video{i}]");

                if (
                    i <
                    renditions.Count - 1)
                {
                    builder.Append(';');
                }
            }

            return builder.ToString();
        }

        // ============================================================
        // RESOLUTION SELECTION
        // ============================================================

        /// <summary>
        /// Selects only resolutions that do not upscale the source.
        ///
        /// Examples:
        ///
        /// 3840x2160
        ///     → 1080p, 720p, 480p
        ///
        /// 1920x1080
        ///     → 1080p, 720p, 480p
        ///
        /// 1280x720
        ///     → 720p, 480p
        ///
        /// 854x480
        ///     → 480p
        ///
        /// 640x360
        ///     → custom 360p
        /// </summary>
        private static IReadOnlyList<VideoRendition>
            SelectRenditions(
                VideoSourceMetadata source)
        {
            List<VideoRendition> selected =
                RenditionLadder
                    .Where(
                        rendition =>
                            rendition.Width <=
                                source.Width &&
                            rendition.Height <=
                                source.Height)
                    .OrderByDescending(
                        rendition =>
                            rendition.Height)
                    .ToList();

            if (selected.Count > 0)
            {
                return selected;
            }

            /*
             * Source is smaller than our lowest ladder.
             * Preserve approximately the original resolution.
             */

            int width =
                MakeEven(source.Width);

            int height =
                MakeEven(source.Height);

            return
            [
                new VideoRendition(
                Name:
                    $"{height}p",

                Width:
                    width,

                Height:
                    height,

                BitrateKbps:
                    900,

                MaxRateKbps:
                    963,

                BufferSizeKbps:
                    1350)
            ];
        }

        // ============================================================
        // AUDIO TRANSCODING
        // ============================================================

        /// <summary>
        /// Converts one source audio stream into an independent
        /// HLS/fMP4 audio rendition.
        ///
        /// The same method is used for:
        ///
        /// - audio embedded in the original movie
        /// - audio uploaded later by an administrator
        ///
        /// The video is never touched here.
        /// </summary>
        private async Task<HlsAudioTrack>
            ConvertAudioTrackAsync(
                string inputFile,
                string movieOutputDirectory,
                int inputStreamIndex,
                string audioId,
                string displayName,
                string language,
                int channels,
                bool isDefault,
                TimeSpan? delay,
                TimeSpan? trimStart,
                CancellationToken cancellationToken)
        {
            string audioDirectory =
                Path.Combine(
                    movieOutputDirectory,
                    "audio",
                    audioId);

            Directory.CreateDirectory(
                audioDirectory);

            ProcessStartInfo startInfo =
                CreateProcessStartInfo(
                    _ffmpegPath);

            startInfo.WorkingDirectory =
                audioDirectory;

            AddArguments(
                startInfo,
                "-y");

            /*
             * Used if uploaded audio starts earlier
             * than the movie timeline.
             */
            if (
                trimStart is { } trim &&
                trim > TimeSpan.Zero)
            {
                AddArguments(
                    startInfo,
                    "-ss",
                    trim.TotalSeconds.ToString(
                        "0.###",
                        CultureInfo.InvariantCulture));
            }

            AddArguments(
                startInfo,
                "-i",
                inputFile,

                /*
                 * Select exactly the audio stream
                 * identified by ffprobe.
                 */
                "-map",
                $"0:{inputStreamIndex}",

                /*
                 * Never copy video.
                 */
                "-vn");

            /*
             * Optional delay.
             *
             * Useful when externally uploaded dubbing
             * starts too early compared with the movie.
             */
            if (
                delay is { } audioDelay &&
                audioDelay > TimeSpan.Zero)
            {
                long milliseconds =
                    (long)
                    audioDelay.TotalMilliseconds;

                AddArguments(
                    startInfo,
                    "-af",
                    $"adelay={milliseconds}:all=1");
            }

            AddArguments(
                startInfo,

                "-c:a",
                "aac",

                "-b:a",
                $"{AudioBitrateKbps}k",

                /*
                 * Currently standardize to stereo.
                 *
                 * Later you can keep 5.1 tracks separately.
                 */
                "-ac",
                "2",

                "-ar",
                "48000",

                "-f",
                "hls",

                "-hls_time",
                SegmentDurationSeconds.ToString(
                    CultureInfo.InvariantCulture),

                "-hls_playlist_type",
                "vod",

                "-hls_segment_type",
                "fmp4",

                "-hls_fmp4_init_filename",
                "init.mp4",

                "-hls_segment_filename",
                "segment_%05d.m4s",

                "index.m3u8");

            ProcessResult result =
                await RunProcessAsync(
                    startInfo,
                    cancellationToken);

            if (result.ExitCode != 0)
            {
                TryDeleteDirectory(
                    audioDirectory);

                throw new InvalidOperationException(
                    "Audio transcoding failed:" +
                    Environment.NewLine +
                    result.StandardError);
            }

            return new HlsAudioTrack(
                Id:
                    audioId,

                Name:
                    displayName,

                Language:
                    NormalizeLanguageCode(
                        language),

                PlaylistPath:
                    ToPlaylistPath(
                        "audio",
                        audioId,
                        "index.m3u8"),

                Bandwidth:
                    AudioBitrateKbps * 1000,

                IsDefault:
                    isDefault,

                Channels:
                    2);
        }

        // ============================================================
        // ADD AUDIO LATER
        // ============================================================

        /// <summary>
        /// Adds a new audio language to an already converted movie.
        ///
        /// IMPORTANT:
        ///
        /// No video transcoding occurs here.
        ///
        /// Flow:
        ///
        /// uploaded audio
        ///     ↓
        /// ffprobe
        ///     ↓
        /// audio HLS conversion
        ///     ↓
        /// update package
        ///     ↓
        /// regenerate master.m3u8
        /// </summary>
        public async Task<HlsAudioTrack>
            AddExternalAudioTrackAsync(
                string audioFile,
                string movieOutputDirectory,
                string displayName,
                string language,
                bool makeDefault = false,
                TimeSpan? delay = null,
                TimeSpan? trimStart = null,
                CancellationToken cancellationToken = default)
        {
            ValidateInputFile(
                audioFile);

            MovieHlsMetadata package =
                await LoadPackageMetadataAsync(
                    movieOutputDirectory,
                    cancellationToken);

            /*
             * Probe uploaded file.
             *
             * It may be:
             *
             * WAV
             * MP3
             * AAC
             * M4A
             * MKV
             * MP4
             * etc.
             */
            MediaMetadata source =
                await ProbeMediaAsync(
                    audioFile,
                    cancellationToken);

            AudioSourceMetadata sourceAudio =
                source.AudioTracks.FirstOrDefault()
                ?? throw new InvalidOperationException(
                    "Uploaded file does not contain audio.");

            string normalizedLanguage =
                NormalizeLanguageCode(
                    language);

            string audioId =
                CreateUniqueAudioId(
                    package,
                    normalizedLanguage,
                    displayName);

            if (makeDefault)
            {
                SetAllAudioTracksToNonDefault(
                    package);
            }

            HlsAudioTrack track =
                await ConvertAudioTrackAsync(
                    inputFile:
                        audioFile,

                    movieOutputDirectory:
                        movieOutputDirectory,

                    inputStreamIndex:
                        sourceAudio.StreamIndex,

                    audioId:
                        audioId,

                    displayName:
                        displayName,

                    language:
                        normalizedLanguage,

                    channels:
                        sourceAudio.Channels,

                    isDefault:
                        makeDefault ||
                        package.AudioTracks.Count == 0,

                    delay:
                        delay,

                    trimStart:
                        trimStart,

                    cancellationToken:
                        cancellationToken);

            package.AudioTracks.Add(
                track);

            EnsureExactlyOneDefaultAudioTrack(
                package);

            await SavePackageMetadataAsync(
                movieOutputDirectory,
                package,
                cancellationToken);

            await RebuildMasterPlaylistAsync(
                movieOutputDirectory,
                package,
                cancellationToken);

            return track;
        }

        // ============================================================
        // REMOVE AUDIO
        // ============================================================

        public async Task RemoveAudioTrackAsync(
            string movieOutputDirectory,
            string audioTrackId,
            CancellationToken cancellationToken = default)
        {
            MovieHlsMetadata package =
                await LoadPackageMetadataAsync(
                    movieOutputDirectory,
                    cancellationToken);

            HlsAudioTrack? track =
                package.AudioTracks
                    .FirstOrDefault(
                        audio =>
                            string.Equals(
                                audio.Id,
                                audioTrackId,
                                StringComparison.OrdinalIgnoreCase));

            if (track is null)
            {
                throw new KeyNotFoundException(
                    $"Audio track '{audioTrackId}' not found.");
            }

            package.AudioTracks.Remove(
                track);

            string directory =
                Path.Combine(
                    movieOutputDirectory,
                    "audio",
                    track.Id);

            if (Directory.Exists(directory))
            {
                Directory.Delete(
                    directory,
                    recursive: true);
            }

            EnsureExactlyOneDefaultAudioTrack(
                package);

            await SavePackageMetadataAsync(
                movieOutputDirectory,
                package,
                cancellationToken);

            await RebuildMasterPlaylistAsync(
                movieOutputDirectory,
                package,
                cancellationToken);
        }

        // ============================================================
        // DEFAULT AUDIO
        // ============================================================

        public async Task SetDefaultAudioTrackAsync(
            string movieOutputDirectory,
            string audioTrackId,
            CancellationToken cancellationToken = default)
        {
            MovieHlsMetadata package =
                await LoadPackageMetadataAsync(
                    movieOutputDirectory,
                    cancellationToken);

            bool exists =
                package.AudioTracks.Any(
                    audio =>
                        string.Equals(
                            audio.Id,
                            audioTrackId,
                            StringComparison.OrdinalIgnoreCase));

            if (!exists)
            {
                throw new KeyNotFoundException(
                    $"Audio track '{audioTrackId}' not found.");
            }

            package.AudioTracks =
                package.AudioTracks
                    .Select(
                        audio =>
                            audio with
                            {
                                IsDefault =
                                    string.Equals(
                                        audio.Id,
                                        audioTrackId,
                                        StringComparison.OrdinalIgnoreCase)
                            })
                    .ToList();

            await SavePackageMetadataAsync(
                movieOutputDirectory,
                package,
                cancellationToken);

            await RebuildMasterPlaylistAsync(
                movieOutputDirectory,
                package,
                cancellationToken);
        }

        // ============================================================
        // MASTER PLAYLIST
        // ============================================================

        /// <summary>
        /// Rebuilds master.m3u8 from package metadata.
        ///
        /// This is intentionally done in C# instead of allowing
        /// FFmpeg to permanently own the master playlist.
        ///
        /// It lets us add/remove audio tracks later without touching
        /// video files.
        /// </summary>
        public async Task RebuildMasterPlaylistAsync(
            string movieOutputDirectory,
            MovieHlsMetadata package,
            CancellationToken cancellationToken = default)
        {
            EnsureExactlyOneDefaultAudioTrack(
                package);

            string playlist =
                BuildMasterPlaylist(
                    package);

            string finalPath =
                Path.Combine(
                    movieOutputDirectory,
                    "master.m3u8");

            string temporaryPath =
                Path.Combine(
                    movieOutputDirectory,
                    $"master_{Guid.NewGuid():N}.tmp");

            await File.WriteAllTextAsync(
                temporaryPath,
                playlist,
                new UTF8Encoding(false),
                cancellationToken);

            /*
             * Atomic-ish replacement:
             *
             * Player should never see a partially
             * written master playlist.
             */
            File.Move(
                temporaryPath,
                finalPath,
                overwrite: true);
        }

        private static string BuildMasterPlaylist(
            MovieHlsMetadata package)
        {
            var builder =
                new StringBuilder();

            builder.AppendLine(
                "#EXTM3U");

            builder.AppendLine(
                "#EXT-X-VERSION:7");

            builder.AppendLine(
                "#EXT-X-INDEPENDENT-SEGMENTS");

            builder.AppendLine();

            bool hasAudio =
                package.AudioTracks.Count > 0;

            // --------------------------------------------------------
            // AUDIO MEDIA
            // --------------------------------------------------------

            foreach (
                HlsAudioTrack audio
                in package.AudioTracks)
            {
                builder.Append(
                    "#EXT-X-MEDIA:");

                builder.Append(
                    "TYPE=AUDIO,");

                builder.Append(
                    "GROUP-ID=\"audio\",");

                builder.Append(
                    $"NAME=\"{EscapePlaylistValue(audio.Name)}\",");

                builder.Append(
                    $"LANGUAGE=\"{EscapePlaylistValue(audio.Language)}\",");

                builder.Append(
                    $"DEFAULT={(audio.IsDefault ? "YES" : "NO")},");

                builder.Append(
                    "AUTOSELECT=YES,");

                builder.Append(
                    $"CHANNELS=\"{audio.Channels}\",");

                builder.Append(
                    $"URI=\"{EscapePlaylistValue(audio.PlaylistPath)}\"");

                builder.AppendLine();
            }

            if (hasAudio)
            {
                builder.AppendLine();
            }

            int maximumAudioBandwidth =
                package.AudioTracks.Count > 0
                    ? package.AudioTracks.Max(
                        audio =>
                            audio.Bandwidth)
                    : 0;

            // --------------------------------------------------------
            // VIDEO VARIANTS
            // --------------------------------------------------------

            foreach (
                HlsVideoVariant video
                in package.VideoVariants)
            {
                int bandwidth =
                    video.Bandwidth +
                    maximumAudioBandwidth;

                int averageBandwidth =
                    video.AverageBandwidth +
                    maximumAudioBandwidth;

                builder.Append(
                    "#EXT-X-STREAM-INF:");

                builder.Append(
                    $"BANDWIDTH={bandwidth},");

                builder.Append(
                    $"AVERAGE-BANDWIDTH={averageBandwidth},");

                builder.Append(
                    $"RESOLUTION={video.Width}x{video.Height},");

                if (hasAudio)
                {
                    /*
                     * Video rendition references the audio group.
                     *
                     * mp4a.40.2 = AAC-LC.
                     */
                    builder.Append(
                        $"CODECS=\"{video.VideoCodec},mp4a.40.2\",");

                    builder.Append(
                        "AUDIO=\"audio\"");
                }
                else
                {
                    builder.Append(
                        $"CODECS=\"{video.VideoCodec}\"");
                }

                builder.AppendLine();

                builder.AppendLine(
                    video.PlaylistPath);
            }

            return builder.ToString();
        }

        // ============================================================
        // PACKAGE METADATA
        // ============================================================

        private async Task SavePackageMetadataAsync(
            string directory,
            MovieHlsMetadata package,
            CancellationToken cancellationToken)
        {
            string finalPath =
                Path.Combine(
                    directory,
                    "package.json");

            string temporaryPath =
                Path.Combine(
                    directory,
                    $"package_{Guid.NewGuid():N}.tmp");

            string json =
                JsonSerializer.Serialize(
                    package,
                    _jsonOptions);

            await File.WriteAllTextAsync(
                temporaryPath,
                json,
                cancellationToken);

            File.Move(
                temporaryPath,
                finalPath,
                overwrite: true);
        }

        private async Task<MovieHlsMetadata>
            LoadPackageMetadataAsync(
                string directory,
                CancellationToken cancellationToken)
        {
            string path =
                Path.Combine(
                    directory,
                    "package.json");

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    "HLS package metadata not found.",
                    path);
            }

            string json =
                await File.ReadAllTextAsync(
                    path,
                    cancellationToken);

            return JsonSerializer
                       .Deserialize<MovieHlsMetadata>(
                           json,
                           _jsonOptions)
                   ?? throw new InvalidOperationException(
                       "Invalid package metadata.");
        }

        // ============================================================
        // AUDIO SELECTION VALIDATION
        // ============================================================

        private static IReadOnlyList<AudioTrackSelectionDto>
            ResolveAudioSelections(
                IReadOnlyList<AudioSourceMetadata> detected,
                IReadOnlyList<AudioTrackSelectionDto>? submitted)
        {
            /*
             * No administrator modifications:
             * use ffprobe metadata directly.
             */
            if (submitted is null)
            {
                return detected
                    .Select(
                        (audio, index) =>
                            new AudioTrackSelectionDto(
                                StreamIndex:
                                    audio.StreamIndex,

                                Name:
                                    audio.Name,

                                Language:
                                    audio.Language,

                                IsDefault:
                                    index == 0))
                    .ToList();
            }

            HashSet<int> validStreams =
                detected
                    .Select(
                        audio =>
                            audio.StreamIndex)
                    .ToHashSet();

            foreach (
                AudioTrackSelectionDto selection
                in submitted)
            {
                if (!validStreams.Contains(
                        selection.StreamIndex))
                {
                    throw new InvalidOperationException(
                        $"Audio stream " +
                        $"{selection.StreamIndex} " +
                        "does not exist.");
                }

                if (string.IsNullOrWhiteSpace(
                        selection.Name))
                {
                    throw new InvalidOperationException(
                        "Audio name cannot be empty.");
                }

                if (string.IsNullOrWhiteSpace(
                        selection.Language))
                {
                    throw new InvalidOperationException(
                        "Audio language cannot be empty.");
                }
            }

            if (
                submitted.Count > 0 &&
                submitted.Count(
                    audio =>
                        audio.IsDefault) != 1)
            {
                throw new InvalidOperationException(
                    "Exactly one audio track must be default.");
            }

            return submitted;
        }

        // ============================================================
        // VIDEO METADATA
        // ============================================================

        private static HlsVideoVariant
            CreateVideoVariantMetadata(
                VideoRendition rendition)
        {
            return new HlsVideoVariant(
                Name:
                    rendition.Name,

                PlaylistPath:
                    ToPlaylistPath(
                        "video",
                        rendition.Name,
                        "index.m3u8"),

                Bandwidth:
                    rendition.MaxRateKbps *
                    1000,

                AverageBandwidth:
                    rendition.BitrateKbps *
                    1000,

                Width:
                    rendition.Width,

                Height:
                    rendition.Height,

                /*
                 * H.264 High Profile Level 4.1.
                 *
                 * In a more advanced implementation,
                 * you could calculate/read this value
                 * from the encoded stream.
                 */
                VideoCodec:
                    "avc1.640029");
        }

        // ============================================================
        // AUDIO ID
        // ============================================================

        private static string CreateUniqueAudioId(
            MovieHlsMetadata package,
            string language,
            string name)
        {
            string baseId =
                SanitizePathPart(
                    $"{NormalizeLanguageCode(language)}-{name}");

            if (string.IsNullOrWhiteSpace(
                    baseId))
            {
                baseId = "audio";
            }

            string result =
                baseId;

            int suffix = 2;

            while (
                package.AudioTracks.Any(
                    audio =>
                        string.Equals(
                            audio.Id,
                            result,
                            StringComparison.OrdinalIgnoreCase)))
            {
                result =
                    $"{baseId}-{suffix}";

                suffix++;
            }

            return result;
        }

        // ============================================================
        // DEFAULT AUDIO HELPERS
        // ============================================================

        private static void SetAllAudioTracksToNonDefault(
            MovieHlsMetadata package)
        {
            package.AudioTracks =
                package.AudioTracks
                    .Select(
                        audio =>
                            audio with
                            {
                                IsDefault = false
                            })
                    .ToList();
        }

        private static void EnsureExactlyOneDefaultAudioTrack(
            MovieHlsMetadata package)
        {
            if (package.AudioTracks.Count == 0)
            {
                return;
            }

            int existingDefault =
                package.AudioTracks.FindIndex(
                    audio =>
                        audio.IsDefault);

            if (existingDefault < 0)
            {
                existingDefault = 0;
            }

            package.AudioTracks =
                package.AudioTracks
                    .Select(
                        (audio, index) =>
                            audio with
                            {
                                IsDefault =
                                    index ==
                                    existingDefault
                            })
                    .ToList();
        }

        // ============================================================
        // LANGUAGE HELPERS
        // ============================================================

        private static string NormalizeLanguageCode(
            string language)
        {
            if (string.IsNullOrWhiteSpace(
                    language))
            {
                return "und";
            }

            string value =
                language
                    .Trim()
                    .ToLowerInvariant();

            return value switch
            {
                "en" or
                "english"
                    => "eng",

                "hu" or
                "hungarian" or
                "magyar"
                    => "hun",

                "de" or
                "ger" or
                "german"
                    => "deu",

                "fr" or
                "fre" or
                "french"
                    => "fra",

                "es" or
                "spanish"
                    => "spa",

                "it" or
                "italian"
                    => "ita",

                "ja" or
                "jp" or
                "japanese"
                    => "jpn",

                _ when value.Length == 3
                    => value,

                _ => value
            };
        }

        private static string GetLanguageDisplayName(
            string language)
        {
            return NormalizeLanguageCode(
                language) switch
            {
                "eng" => "English",
                "hun" => "Magyar",
                "deu" => "Deutsch",
                "fra" => "Français",
                "spa" => "Español",
                "ita" => "Italiano",
                "jpn" => "Japanese",

                _ => "Audio"
            };
        }

        // ============================================================
        // FFPROBE TAG HELPERS
        // ============================================================

        private static string? GetOptionalTag(
            IReadOnlyDictionary<string, string>? tags,
            string key)
        {
            if (tags is null)
            {
                return null;
            }

            foreach (
                (string tagKey, string value)
                in tags)
            {
                if (
                    string.Equals(
                        tagKey,
                        key,
                        StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(
                        value))
                {
                    return value;
                }
            }

            return null;
        }

        private static string GetTag(
            IReadOnlyDictionary<string, string>? tags,
            string key,
            string fallback)
        {
            return GetOptionalTag(
                       tags,
                       key)
                   ?? fallback;
        }

        // ============================================================
        // PROCESS HANDLING
        // ============================================================

        private static ProcessStartInfo
            CreateProcessStartInfo(
                string executable)
        {
            return new ProcessStartInfo
            {
                FileName =
                    executable,

                RedirectStandardOutput =
                    true,

                RedirectStandardError =
                    true,

                UseShellExecute =
                    false,

                CreateNoWindow =
                    true
            };
        }

        /// <summary>
        /// Adds arguments individually instead of manually building
        /// one huge command string.
        ///
        /// This avoids most quoting/path problems.
        /// </summary>
        private static void AddArguments(
            ProcessStartInfo process,
            params string[] arguments)
        {
            foreach (
                string argument
                in arguments)
            {
                process.ArgumentList.Add(
                    argument);
            }
        }

        private static async Task<ProcessResult>
            RunProcessAsync(
                ProcessStartInfo startInfo,
                CancellationToken cancellationToken)
        {
            using var process =
                new Process
                {
                    StartInfo =
                        startInfo
                };

            try
            {
                if (!process.Start())
                {
                    throw new InvalidOperationException(
                        $"Could not start " +
                        $"{startInfo.FileName}.");
                }

                /*
                 * Read both streams asynchronously
                 * to avoid process deadlocks.
                 */
                Task<string> stdout =
                    process.StandardOutput
                        .ReadToEndAsync();

                Task<string> stderr =
                    process.StandardError
                        .ReadToEndAsync();

                await process.WaitForExitAsync(
                    cancellationToken);

                return new ProcessResult(
                    ExitCode:
                        process.ExitCode,

                    StandardOutput:
                        await stdout,

                    StandardError:
                        await stderr);
            }
            catch (OperationCanceledException)
            {
                TryKillProcess(
                    process);

                throw;
            }
        }

        private static void TryKillProcess(
            Process process)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(
                        entireProcessTree: true);
                }
            }
            catch
            {
                // Preserve original exception.
            }
        }

        // ============================================================
        // PARSING HELPERS
        // ============================================================

        private static double ParseFrameRate(
            string? value)
        {
            if (
                string.IsNullOrWhiteSpace(
                    value) ||
                value == "0/0")
            {
                return 0;
            }

            string[] parts =
                value.Split('/');

            if (
                parts.Length == 2 &&
                double.TryParse(
                    parts[0],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double numerator) &&
                double.TryParse(
                    parts[1],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double denominator) &&
                denominator != 0)
            {
                return numerator /
                       denominator;
            }

            return double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double result)
                    ? result
                    : 0;
        }

        private static TimeSpan ParseDuration(
            string? value)
        {
            if (
                !double.TryParse(
                    value,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double seconds) ||
                seconds < 0)
            {
                return TimeSpan.Zero;
            }

            return TimeSpan.FromSeconds(
                seconds);
        }

        private static TimeSpan ResolveDuration(
            string? streamDuration,
            TimeSpan formatDuration)
        {
            TimeSpan duration =
                ParseDuration(
                    streamDuration);

            return duration > TimeSpan.Zero
                ? duration
                : formatDuration;
        }

        private static int ParseInteger(
            string? value,
            int fallback)
        {
            return int.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int result)
                    ? result
                    : fallback;
        }

        private static int MakeEven(
            int value)
        {
            if (value < 2)
            {
                return 2;
            }

            return value % 2 == 0
                ? value
                : value - 1;
        }

        // ============================================================
        // PATH HELPERS
        // ============================================================

        private static string SanitizePathPart(
            string value)
        {
            string result =
                value
                    .Trim()
                    .ToLowerInvariant();

            result =
                Regex.Replace(
                    result,
                    @"[^a-z0-9]+",
                    "-");

            return result.Trim('-');
        }

        private static string ToPlaylistPath(
            params string[] parts)
        {
            /*
             * HLS URLs always use /
             * even when server filesystem is Windows.
             */
            return string.Join(
                '/',
                parts.Select(
                    part =>
                        part
                            .Replace('\\', '/')
                            .Trim('/')));
        }

        private static string EscapePlaylistValue(
            string value)
        {
            return value
                .Replace(
                    "\\",
                    "\\\\")
                .Replace(
                    "\"",
                    "\\\"");
        }

        private static void ValidateInputFile(
            string path)
        {
            if (string.IsNullOrWhiteSpace(
                    path))
            {
                throw new ArgumentException(
                    "Input file is required.");
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    "Input file does not exist.",
                    path);
            }
        }

        private static void TryDeleteDirectory(
            string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(
                        path,
                        recursive: true);
                }
            }
            catch
            {
                // Preserve original transcoding error.
            }
        }

        private sealed record ProcessResult(
            int ExitCode,
            string StandardOutput,
            string StandardError);
    }
}
