using TranscodeWorker.Models;

namespace TranscodeWorker.Services
{
    public class FfmpegService
    {
        private const string FfmpegExecutable = "ffmpeg";
        private const string SegmentDurationInSeconds = "6";
        private const string VariantPlaylistfileName = "index.m3u8";
        private static readonly VideoRendition[] Ladder =
            [
                new("1080p", 1920, 1080, 5000, 5350, 7500),
                new("720p", 1280, 720, 2800, 2996, 4200),
                new("480p", 854, 480, 1400, 1498, 2100)
            ];

        public static List<VideoRendition> SelectRenditions(VideoSource source)
        {
            List<VideoRendition> selected = [.. Ladder.Where(r => r.Width <= source.Width && r.Height <= source.Height)];
            if (selected.Count > 0) return selected;

            int width = Math.Max(2, source.Width / 2 * 2);
            int height = Math.Max(2, source.Height / 2 * 2);
            return [new VideoRendition($"{height}p", width, height, 900, 963, 1350)];
        }

        public static async Task ConvertVideoAsync(string inputPath, string outputPath,
            VideoSource source, List<VideoRendition> renditions, CancellationToken ct)
        {
            foreach (VideoRendition rendition in renditions)
            {
                string directory = Path.Combine(outputPath, "video", rendition.Name);
                Directory.CreateDirectory(directory);
                string filter = $"scale={rendition.Width}:{rendition.Height}:force_original_aspect_ratio=decrease," +
                    $"pad={rendition.Width}:{rendition.Height}:(ow-iw)/2:(oh-ih)/2," +
                    "setsar=1";

                await FfmpegProcessRunner.RunAsync(FfmpegExecutable,
                [
                    "-y", "-i", inputPath, "-map", $"0:{source.StreamIndex}", "-an",
                    "-vf", filter,
                    "-c:v", "libx264",
                    "-preset", "veryfast",
                    "-profile:v", "high",
                    "-level:v", "4.1",
                    "-pix_fmt", "yuv420p",
                    "-b:v", $"{rendition.BitrateKbps}k",
                    "-maxrate", $"{rendition.MaxRateKbps}k",
                    "-bufsize", $"{rendition.BufferKbps}k",
                    "-sc_threshold", "0",
                    "-force_key_frames", $"expr:gte(t,n_forced*{SegmentDurationInSeconds})",
                    "-f", "hls",
                    "-hls_time", SegmentDurationInSeconds,
                    "-hls_playlist_type", "vod",
                    "-hls_segment_type", "fmp4",
                    "-hls_flags", "independent_segments",
                    "-hls_fmp4_init_filename", "init.mp4",
                    "-hls_segment_filename", "segment_%05d.m4s", VariantPlaylistfileName
                ], directory, ct);
            }
        }

        public static async Task<List<HlsAudioTrack>> ConvertAudioAsync(string inputPath,
            string outputPath, List<AudioSource> audioSources, CancellationToken ct)
        {
            List<HlsAudioTrack> result = [];
            for (int i = 0; i < audioSources.Count; i++)
            {
                AudioSource source = audioSources[i];
                string id = $"track-{i + 1}";
                string directory = Path.Combine(outputPath, "audio", id);
                Directory.CreateDirectory(directory);

                await FfmpegProcessRunner.RunAsync(FfmpegExecutable,
                [
                    "-y", "-i", inputPath, "-map", $"0:{source.StreamIndex}", "-vn",
                    "-c:a", "aac",
                    "-b:a", "128k",
                    "-ac", "2",
                    "-ar", "48000",
                    "-f", "hls",
                    "-hls_time", SegmentDurationInSeconds,
                    "-hls_playlist_type", "vod",
                    "-hls_segment_type", "fmp4",
                    "-hls_fmp4_init_filename", "init.mp4",
                    "-hls_segment_filename", "segment_%05d.m4s", VariantPlaylistfileName
                ], directory, ct);

                result.Add(new HlsAudioTrack(source.Name, source.Language,
                    $"audio/{id}/{VariantPlaylistfileName}", i == 0));
            }
            return result;
        }
    }
}
