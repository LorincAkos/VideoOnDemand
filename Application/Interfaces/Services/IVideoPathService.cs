using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IVideoPathService
    {
        string GetTempDirectory(int uploadId);
        string GetRawDirectory(MediaAssetEntity mediaAsset);
        string GetRawPath(MediaAssetEntity mediaAsset, string extension);
        string GetHlsDirectory(MediaAssetEntity mediaAsset);
        string GetMasterPlaylistPath(MediaAssetEntity mediaAsset);
        string GetHlsSeasonFolderPath(SeasonEntity season);
        string GetRawSeasonFolderPath(SeasonEntity season);
        string GetHlsSeriesFolderPath(SeriesEntity series);
        string GetRawSeriesFolderPath(SeriesEntity series);
    }
}
