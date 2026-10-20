namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IVideoRepository
    {
        bool IsValidPath(string path);
        bool IsFileExist( string path);
        string GetFullPath(string videoId, string path);
        //Task<MediaAssetEntity?> GetMediaAssetByMovieIdAsync(int movieId);
    }
}
