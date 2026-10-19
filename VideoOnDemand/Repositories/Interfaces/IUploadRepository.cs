using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Repositories.Interfaces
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
