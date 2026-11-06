using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;

namespace Application.Interfaces.Services
{
    public interface IMediaAssetService
    {
        public Task<List<MediaAssetListDto>> GetListAsync(CancellationToken ct);
        public Task<bool> DeleteFilesAsync(int mediaAssetId, CancellationToken ct);
    }
}
