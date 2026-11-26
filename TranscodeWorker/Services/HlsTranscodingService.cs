using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Options;
using TranscodeWorker.Models;
using TranscodeWorker.Options;

namespace TranscodeWorker.Services
{
    public class HlsTranscodingService(
    IVideoPathService videoPathService,
    IMovieRepository movieRepository,
    IEpisodeRepository episodeRepository,
    IOptions<FfmpegOptions> options)
    {
        private readonly FfmpegOptions settings = options.Value;
        public async Task ConvertAsync(MediaAssetEntity mediaAsset, CancellationToken ct)
        {
            string inputPath = videoPathService.GetRawPath(mediaAsset, mediaAsset.OriginalExtension);
            string outputPath = videoPathService.GetHlsDirectory(mediaAsset);

            MediaMetadata metadata = await MediaProbeService.ProbeAsync(inputPath, settings, ct);

            if (metadata.Video is null)
                throw new InvalidOperationException(
                    "No video stream found.");

            Directory.CreateDirectory(outputPath);

            List<VideoRendition> renditions = FfmpegService.SelectRenditions(metadata.Video);

            await FfmpegService.ConvertVideoAsync(
                inputPath, outputPath, metadata.Video,
                renditions, settings, ct);

            List<HlsAudioTrack> audioTracks = await FfmpegService.ConvertAudioAsync(
                inputPath, outputPath, metadata.AudioTracks, settings, ct);

            await HlsPlaylistService.CreateAsync(outputPath, renditions, audioTracks, ct);

            int duration = (int)Math.Round(metadata.Duration);

            if (mediaAsset.MovieId is int movieId)
            {
                await movieRepository.UpdateDurationAsync(movieId, duration, ct);
            }
            else if (mediaAsset.EpisodeId is int episodeId)
            {
                await episodeRepository.UpdateDurationAsync(episodeId, duration, ct);
            }

        }
    }
}
