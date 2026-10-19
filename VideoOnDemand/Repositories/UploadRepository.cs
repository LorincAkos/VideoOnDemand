using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class UploadRepository(AppDbContext context) : IUploadRepository
    {
        public async Task<UploadSessionEntity> AddAsync(
        UploadSessionEntity session,
        CancellationToken cancellationToken)
        {
            context.UploadSessions.Add(session);

            await context.SaveChangesAsync(cancellationToken);

            return session;
        }

        public async Task<UploadSessionEntity?> GetAsync(
            int uploadId,
            CancellationToken cancellationToken)
        {
            return await context.UploadSessions
                .Include(u => u.Chunks).Include(u => u.MediaAsset)
                .FirstOrDefaultAsync(
                    u => u.Id == uploadId,
                    cancellationToken);
        }

        public async Task AddChunkAsync(
            UploadedChunkEntity chunk,
            CancellationToken cancellationToken)
        {
            context.UploadedChunks.Add(chunk);

            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateStatusAsync(
            int uploadId,
            UploadStatus status,
            CancellationToken cancellationToken)
        {
            await context.UploadSessions
                .Where(x => x.Id == uploadId)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.Status,
                        status),
                    cancellationToken);
        }
    }
}
