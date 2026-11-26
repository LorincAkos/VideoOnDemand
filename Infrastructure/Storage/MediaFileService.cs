using Application.Interfaces.Services;
using Domain.Entities;

namespace Infrastructure.Storage
{
    public class MediaFileService(IVideoPathService videoPathService) : IMediaFileService
    {
        public void DeleteTemp(string path)
        {
            DeleteDirectoryIfExists(path);
        }

        public void DeleteRaw(MediaAssetEntity mediaAsset)
        {
            string path = videoPathService.GetRawDirectory(mediaAsset);
            DeleteDirectoryIfExists(path);
        }

        public void DeleteHls(MediaAssetEntity mediaAsset)
        {
            string path = videoPathService.GetHlsDirectory(mediaAsset);
            DeleteDirectoryIfExists(path);
        }

        public void DeleteAll(MediaAssetEntity mediaAsset)
        {
            DeleteRaw(mediaAsset);
            DeleteHls(mediaAsset);
        }

        public void DeleteSeasonFolder(SeasonEntity season)
        {
            string hlsPath = videoPathService.GetHlsSeasonFolderPath(season);
            string rawPath = videoPathService.GetRawSeasonFolderPath(season);

            DeleteDirectoryIfExists(hlsPath);
            DeleteDirectoryIfExists(rawPath);
        }

        public void DeleteSeriesFolder(SeriesEntity series)
        {
            string hlsPath = videoPathService.GetHlsSeriesFolderPath(series);
            string rawPath = videoPathService.GetRawSeriesFolderPath(series);

            DeleteDirectoryIfExists(hlsPath);
            DeleteDirectoryIfExists(rawPath);
        }

        public bool IsFileExist(string path)
        {
            return File.Exists(path);
        }

        private static void DeleteDirectoryIfExists(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
    }
}
