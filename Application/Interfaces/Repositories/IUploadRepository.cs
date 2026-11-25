using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUploadRepository
    {
        Task<UploadSessionEntity> AddAsync(UploadSessionEntity session, CancellationToken ct);
        Task<UploadSessionEntity?> GetAsync(int uploadId, CancellationToken ct);
        Task<UploadSessionEntity?> GetByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct);
        Task AddChunkAsync(UploadedChunkEntity chunk, CancellationToken ct);
        Task CompleteUploadAsync(int uploadId, string extension, CancellationToken ct);
        Task RemoveByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct);
        Task<bool> Delete(int uplaodId, CancellationToken ct);
    }
}
