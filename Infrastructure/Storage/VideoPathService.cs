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
            var relativeRootPath = configuration["VideoStorage:RootPath"]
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
            Location location = GetMediaLocation(mediaAsset);

            return Path.Combine(
                rootPath, "Raw", location.Type, location.Id.ToString());
        }

        public string GetRawPath(MediaAssetEntity mediaAsset, string extension)
        {
            return Path.Combine(
                GetRawDirectory(mediaAsset),
                $"original{extension}");
        }

        public string GetHlsDirectory(MediaAssetEntity mediaAsset)
        {
            Location location = GetMediaLocation(mediaAsset);

            return Path.Combine(rootPath, "Hls", location.Type, location.Id.ToString());
        }

        public string GetMasterPlaylistPath(MediaAssetEntity mediaAsset)
        {
            return Path.Combine(
                GetHlsDirectory(mediaAsset),
                "master.m3u8");
        }

        private static Location GetMediaLocation(MediaAssetEntity mediaAsset)
        {
            if (mediaAsset.MovieId is int movie)
                return new("Movie", movie);

            if (mediaAsset.EpisodeId is int episode)
                return new("Episode", episode);

            throw new InvalidOperationException(
                "Media asset is not associated with a movie or episode.");
        }
    }
}
