using Infrastructure.Persistence;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class VideoRepository(AppDbContext context) : IVideoRepository
    {
        private readonly string hlsRoot = @"E:\Clips\Final\HLS";
        public string GetFullPath(string videoId, string path)
        {
            return Path.Combine(hlsRoot, videoId, path);
        }

        public bool IsFileExist(string path)
        {
            return File.Exists(path);
        }

        public bool IsValidPath(string path)
        {
            return !path.Contains("..");
        }

    }
}
