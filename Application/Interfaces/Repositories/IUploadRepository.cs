using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IUploadRepository
    {
       public Task<UploadSessionEntity> AddAsync(
        UploadSessionEntity session,
        CancellationToken cancellationToken);

        public Task<UploadSessionEntity?> GetAsync(
            int uploadId,
            CancellationToken cancellationToken);

        public Task AddChunkAsync(
            UploadedChunkEntity chunk,
            CancellationToken cancellationToken);

        public Task UpdateStatusAsync(
            int uploadId,
            UploadStatus status,
            CancellationToken cancellationToken);
    }
}
