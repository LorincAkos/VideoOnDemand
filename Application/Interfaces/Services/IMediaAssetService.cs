using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;

namespace Application.Interfaces.Services
{
    public interface IMediaAssetService
    {
        public Task<List<MediaAssetListDto>> GetListAsync();
        public Task<bool> DeleteFilesAsync(int mediaAssetId);
    }
}
