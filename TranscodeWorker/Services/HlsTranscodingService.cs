using System;
using System.Collections.Generic;
using System.Text;
using TranscodeWorker.Models;

namespace TranscodeWorker.Services
{
    public class HlsTranscodingService(
    MediaProbeService probe,
    FfmpegService ffmpeg,
    HlsPlaylistService playlist)
    {
        public async Task ConvertAsync(
        string inputPath,
        string outputPath,
        CancellationToken ct)
        {
            MediaMetadata metadata = await probe.ProbeAsync(inputPath, ct);

            if (metadata.Video is null)
                throw new InvalidOperationException(
                    "No video stream found.");

            Directory.CreateDirectory(outputPath);

            var renditions = ffmpeg.SelectRenditions(metadata.Video);

            await ffmpeg.ConvertVideoAsync(
                inputPath, outputPath, metadata.Video,
                renditions, ct);

            var audioTracks = await ffmpeg.ConvertAudioAsync(
                inputPath, outputPath, metadata.AudioTracks, ct);

            await playlist.CreateAsync(
                outputPath, renditions, audioTracks, ct);
        }
    }
}
