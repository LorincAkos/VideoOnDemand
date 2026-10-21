using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IVideoPathService
    {
        public string GetTempDirectory(int uploadId);
        public string GetRawDirectory(MediaAssetEntity mediaAsset);
        public string GetRawPath(MediaAssetEntity mediaAsset,string extension);
        public string GetHlsDirectory(MediaAssetEntity mediaAsset);
        public string GetMasterPlaylistPath(MediaAssetEntity mediaAsset);
    }
}
