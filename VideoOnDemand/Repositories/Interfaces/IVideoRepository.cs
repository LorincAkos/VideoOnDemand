using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IVideoRepository
    {
        bool IsValidPath(string path);
        bool IsFileExist(string videoId, string path);
        string GetFullPath(string videoId, string path);
        Task<MediaAssetEntity?> GetMediaAssetByMovieIdAsync(int movieId);
        bool FileExists(string fullPath);
    }
}
