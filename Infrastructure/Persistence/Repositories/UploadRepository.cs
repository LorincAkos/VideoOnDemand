using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UploadRepository(AppDbContext context) : IUploadRepository
    {
        public async Task<UploadSessionEntity> AddAsync(UploadSessionEntity session, CancellationToken ct)
        {
            context.UploadSessions.Add(session);

            await context.SaveChangesAsync(ct);

            return session;
        }

        public async Task<UploadSessionEntity?> GetAsync(int uploadId, CancellationToken ct)
        {
            return await context.UploadSessions
                .Include(u => u.Chunks).Include(u => u.MediaAsset)
                .FirstOrDefaultAsync(u => u.Id == uploadId, ct);
        }

        public async Task AddChunkAsync(UploadedChunkEntity chunk, CancellationToken ct)
        {
            context.UploadedChunks.Add(chunk);

            await context.SaveChangesAsync(ct);
        }

        public async Task UpdateStatusAsync(int uploadId, UploadStatus status, CancellationToken ct)
        {
            await context.UploadSessions
                .Where(x => x.Id == uploadId)
                .ExecuteUpdateAsync(s => 
                    s.SetProperty(x => x.Status, status), ct);
        }
    }
}
