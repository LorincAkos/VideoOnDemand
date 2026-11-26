using Application.Constants;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Storage
{
    public class VideoPathService : IVideoPathService
    {
        private sealed record Location(string Type, int Id);
        private readonly string rootPath;
        public VideoPathService(
         IConfiguration configuration,
         IHostEnvironment environment)
        {
            string relativeRootPath = configuration["VideoStorage:RootPath"]
                ?? throw new InvalidOperationException(
                    "Video storage root path is not configured.");

            rootPath = Path.GetFullPath(
                Path.Combine(
                    environment.ContentRootPath,
                    relativeRootPath));
        }

        public string GetTempDirectory(int uploadId)
        {
            return Path.Combine(
                rootPath, "Temp", uploadId.ToString());
        }

        public string GetRawDirectory(MediaAssetEntity mediaAsset)
        {
            return Path.Combine(
                rootPath, "Raw", GetMediaRelativePath(mediaAsset));
        }

        public string GetRawPath(MediaAssetEntity mediaAsset, string extension)
        {
            return Path.Combine(
                GetRawDirectory(mediaAsset),
                $"original{extension}");
        }

        public string GetHlsDirectory(MediaAssetEntity mediaAsset)
        {
            return Path.Combine(rootPath, "Hls", GetMediaRelativePath(mediaAsset));
        }

        public string GetMasterPlaylistPath(MediaAssetEntity mediaAsset)
        {
            return Path.Combine(GetHlsDirectory(mediaAsset), HlsConstants.MasterPlaylistFileName);
        }

        public string GetHlsSeasonFolderPath(SeasonEntity season)
        {
            string relativePath = Path.Combine(nameof(SeriesEntity), season.SeriesId.ToString(), season.Id.ToString());
            return Path.Combine(rootPath, "Hls", relativePath);
        }

        public string GetRawSeasonFolderPath(SeasonEntity season)
        {
            string relativePath = Path.Combine(nameof(SeriesEntity), season.SeriesId.ToString(), season.Id.ToString());
            return Path.Combine(rootPath, "Raw", relativePath);
        }

        public string GetHlsSeriesFolderPath(SeriesEntity series)
        {
            string relativePath = Path.Combine(nameof(SeriesEntity), series.Id.ToString());
            return Path.Combine(rootPath, "Hls", relativePath);
        }

        public string GetRawSeriesFolderPath(SeriesEntity series)
        {
            string relativePath = Path.Combine(nameof(SeriesEntity), series.Id.ToString());
            return Path.Combine(rootPath, "Raw", relativePath);
        }

        private static string GetMediaRelativePath(MediaAssetEntity mediaAsset)
        {
            if (mediaAsset.MovieId is int movieId)
            {
                return Path.Combine(nameof(MovieEntity), movieId.ToString());
            }

            if (mediaAsset.EpisodeId is int episodeId)
            {
                EpisodeEntity episode = mediaAsset.Episode
                    ?? throw new InvalidOperationException(
                        "The episode must be loaded to resolve its video path.");

                SeasonEntity season = episode.Season
                    ?? throw new InvalidOperationException(
                        "The season must be loaded to resolve the episode's video path.");

                return Path.Combine(
                    nameof(SeriesEntity),
                    season.SeriesId.ToString(),
                    episode.SeasonId.ToString(),
                    episodeId.ToString());
            }

            throw new InvalidOperationException(
                "Media asset is not associated with a movie or episode.");
        }
    }
}
