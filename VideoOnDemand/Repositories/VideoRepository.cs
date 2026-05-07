using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class VideoRepository : IVideoRepository
    {
        private readonly string hlsRoot = @"E:\Clips\Final\HLS";
        public string GetFullPath(string videoId, string path)
        {
            return Path.Combine(hlsRoot, videoId, path);
        }

        public bool IsFileExist(string videoId, string path)
        {
            return File.Exists(GetFullPath(videoId, path));
        }

        public bool IsValidPath(string path)
        {
            return !path.Contains("..");
        }
    }
}
