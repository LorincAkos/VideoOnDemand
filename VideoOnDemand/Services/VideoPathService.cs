using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Services
{
    public class VideoPathServicee(IConfiguration configuration)
    {
        private readonly string rootPath =
        configuration["VideoStorage:RootPath"]
        ?? throw new InvalidOperationException(
            "Video storage root path is not configured.");

        public string GetTempDirectory(int uploadId)
        {
            return Path.Combine(
                rootPath, "Temp", uploadId.ToString());
        }

        public string GetRawDirectory(MediaAssetEntity asset)
        {
            var (type, id) = GetMediaLocation(asset);

            return Path.Combine(
                rootPath, "Raw", type, id.ToString());
        }

        public string GetRawPath(
            MediaAssetEntity asset,
            string extension)
        {
            return Path.Combine(
                GetRawDirectory(asset),
                $"original{extension}");
        }

        public string GetHlsDirectory(MediaAssetEntity asset)
        {
            var (type, id) = GetMediaLocation(asset);

            return Path.Combine(
                rootPath, "Hls", type, id.ToString());
        }

        public string GetMasterPlaylistPath(MediaAssetEntity asset)
        {
            return Path.Combine(
                GetHlsDirectory(asset),
                "master.m3u8");
        }

        private static (string Type, int Id) GetMediaLocation(
            MediaAssetEntity asset)
        {
            if (asset.MovieId is int movieId)
                return ("Movie", movieId);

            if (asset.EpisodeId is int episodeId)
                return ("Episode", episodeId);

            throw new InvalidOperationException(
                "Media asset is not associated with a movie or episode.");
        }
    }
}
