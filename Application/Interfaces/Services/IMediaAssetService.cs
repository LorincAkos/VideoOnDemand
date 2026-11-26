using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;

namespace Application.Interfaces.Services
{
    public interface IMediaAssetService
    {
        Task<List<MediaAssetListDto>> GetListAsync(CancellationToken ct);
        Task<bool> DeleteFilesAsync(int mediaAssetId, CancellationToken ct);
    }
}
