using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IMediaFileService
    {
        void DeleteTemp(string path);
        void DeleteRaw(MediaAssetEntity mediaAsset);
        void DeleteHls(MediaAssetEntity mediaAsset);
        void DeleteAll(MediaAssetEntity mediaAsset);
        void DeleteSeasonFolder(SeasonEntity season);
        void DeleteSeriesFolder(SeriesEntity series);
        bool IsFileExist(string path);
    }
}
