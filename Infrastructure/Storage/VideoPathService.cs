using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Storage
{
    public class VideoPathService : IVideoPathService
    {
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
            var (type, id) = GetMediaLocation(mediaAsset);

            return Path.Combine(
                rootPath, "Raw", type, id.ToString());
        }

        public string GetRawPath(MediaAssetEntity mediaAsset, string extension)
        {
            return Path.Combine(
                GetRawDirectory(mediaAsset),
                $"original{extension}");
        }

        public string GetHlsDirectory(MediaAssetEntity mediaAsset)
        {
            (string? type, int id) = GetMediaLocation(mediaAsset);

            return Path.Combine(rootPath, "Hls", type, id.ToString());
        }

        public string GetMasterPlaylistPath(MediaAssetEntity mediaAsset)
        {
            return Path.Combine(
                GetHlsDirectory(mediaAsset),
                "master.m3u8");
        }

        //private sealed record Abc()

        private static (string Type, int Id) GetMediaLocation(MediaAssetEntity mediaAsset)
        {
            if (mediaAsset.MovieId is int movie)
                return ("Movie", movie);

            if (mediaAsset.EpisodeId is int episode)
                return ("Episode", episode);

            throw new InvalidOperationException(
                "Media asset is not associated with a movie or episode.");
        }
    }
}
