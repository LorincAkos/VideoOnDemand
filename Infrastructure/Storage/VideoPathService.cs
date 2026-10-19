using Application.Interfaces.Services;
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

        public string GetRawDirectory(int? movieId, int? episodeId)
        {
            var (type, id) = GetMediaLocation(movieId, episodeId);

            return Path.Combine(
                rootPath, "Raw", type, id.ToString());
        }

        public string GetRawPath(
            int? movieId,
            int? episodeId,
            string extension)
        {
            return Path.Combine(
                GetRawDirectory(movieId, episodeId),
                $"original{extension}");
        }

        public string GetHlsDirectory(int? movieId, int? episodeId)
        {
            var (type, id) = GetMediaLocation(movieId, episodeId);

            return Path.Combine(
                rootPath, "Hls", type, id.ToString());
        }

        public string GetMasterPlaylistPath(
            int? movieId,
            int? episodeId)
        {
            return Path.Combine(
                GetHlsDirectory(movieId, episodeId),
                "master.m3u8");
        }

        private static (string Type, int Id) GetMediaLocation(
            int? movieId,
            int? episodeId)
        {
            if (movieId is int movie)
                return ("Movie", movie);

            if (episodeId is int episode)
                return ("Episode", episode);

            throw new InvalidOperationException(
                "Media asset is not associated with a movie or episode.");
        }
    }
}
