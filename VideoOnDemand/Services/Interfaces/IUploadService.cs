using VideoOnDemand.Models.DTOs.Upload;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IUploadService
    {
        Task<UploadSessionDto> CreateAsync(CreateUploadDto dto, CancellationToken ct);
        Task<UploadSessionDto?> GetAsync(int uploadId, CancellationToken ct);
        Task<UploadSessionDto?> GetByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct);
        Task UploadChunkAsync(int uploadId, int index, Stream content, CancellationToken ct);
        Task<int> CompleteAsync(int uploadId, CancellationToken ct);
        Task<bool> DeleteAsync(int uploadId, CancellationToken ct);
    }
}
