using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Infrastructure.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using TranscodeWorker.Models;

namespace TranscodeWorker.Services
{
    public class HlsTranscodingService(
    MediaProbeService probe,
    FfmpegService ffmpeg,
    HlsPlaylistService playlist,
    IVideoPathService videoPathService,
    IMovieRepository movieRepository,
    IEpisodeRepository episodeRepository)
    {
        public async Task ConvertAsync(
            MediaAssetEntity mediaAsset,
        CancellationToken ct)
        {
            string inputPath = videoPathService.GetRawPath(mediaAsset, mediaAsset.OriginalExtension);
            string outputPath = videoPathService.GetHlsDirectory(mediaAsset);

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

            int duration = (int)Math.Round(metadata.Duration);

            if (mediaAsset.MovieId is int movieId)
            {
                await movieRepository.UpdateDurationAsync(movieId, duration);
            }
            else if (mediaAsset.EpisodeId is int episodeId) 
            {
                await episodeRepository.UpdateDurationAsync(episodeId,duration);
            }

        }
    }
}
