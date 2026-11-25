using Application.Interfaces.Services;
using Domain.Entities;

namespace Infrastructure.Storage
{
    public class MediaFileService(IVideoPathService videoPathService) : IMediaFileService
    {
        public void DeleteTemp(string path)
        {
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }

        public void DeleteRaw(MediaAssetEntity mediaAsset)
        {
            string path = videoPathService.GetRawDirectory(mediaAsset);

            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);

        }

        public void DeleteHls(MediaAssetEntity mediaAsset)
        {
            string path = videoPathService.GetHlsDirectory(mediaAsset);

            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);

        }

        public void DeleteAll(MediaAssetEntity mediaAsset)
        {
            DeleteRaw(mediaAsset);
            DeleteHls(mediaAsset);
        }
    }
}
