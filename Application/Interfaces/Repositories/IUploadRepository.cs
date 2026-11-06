using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IUploadRepository
    {
        Task<UploadSessionEntity> AddAsync(UploadSessionEntity session, CancellationToken ct);
        Task<UploadSessionEntity?> GetAsync(int uploadId, CancellationToken ct);
        Task AddChunkAsync(UploadedChunkEntity chunk, CancellationToken ct);
        Task UpdateStatusAsync(int uploadId, UploadStatus status, CancellationToken ct);
    }
}
