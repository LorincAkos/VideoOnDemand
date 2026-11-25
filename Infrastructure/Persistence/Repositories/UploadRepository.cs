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
                .Include(u => u.Chunks)
                .Include(u => u.MediaAsset)
                .FirstOrDefaultAsync(u => u.Id == uploadId, ct);
        }


        public async Task<UploadSessionEntity?> GetByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct)
        {
            return await context.UploadSessions
                .Include(u => u.Chunks)
                .FirstOrDefaultAsync(u => u.MediaAssetId == mediaAssetId, ct);
        }

        public async Task AddChunkAsync(UploadedChunkEntity chunk, CancellationToken ct)
        {
            context.UploadedChunks.Add(chunk);

            await context.SaveChangesAsync(ct);
        }

        public async Task CompleteUploadAsync(int uploadId, string extension, CancellationToken ct)
        {
            UploadSessionEntity session = await context.UploadSessions
                .AsTracking()
                .Include(upload => upload.MediaAsset)
                .SingleAsync(upload => upload.Id == uploadId, ct);

            MediaAssetEntity mediaAsset = session.MediaAsset
                ?? throw new KeyNotFoundException("Media asset not found.");

            session.Status = UploadStatus.Completed;
            mediaAsset.OriginalExtension = extension;
            mediaAsset.Status = MediaAssetStatus.Uploaded;

            await context.SaveChangesAsync(ct);

        }

        public async Task RemoveByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct)
        {
            UploadSessionEntity? entity = await context.UploadSessions.SingleOrDefaultAsync(s => s.MediaAssetId == mediaAssetId, ct);

            if (entity is not null)
            {
                context.Remove(entity);
            }
        }

        public async Task<bool> Delete(int uplaodId, CancellationToken ct)
        {
            return await context.UploadSessions
              .Where(u => u.Id == uplaodId)
              .ExecuteDeleteAsync(ct) > 0;

        }
    }
}
