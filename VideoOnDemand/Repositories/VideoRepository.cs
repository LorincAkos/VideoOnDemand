using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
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

        public bool IsFileExist(string videoId, string path)
        {
            return File.Exists(GetFullPath(videoId, path));
        }

        public bool IsValidPath(string path)
        {
            return !path.Contains("..");
        }

        //for DB
        public async Task<MediaAssetEntity?> GetMediaAssetByMovieIdAsync(int movieId)
        {
            return await context.MediaAssets
                .FirstOrDefaultAsync(ma => ma.MovieId == movieId);
        }

        public bool FileExists(string fullPath)
        {
            return File.Exists(fullPath);
        }
    }
}
