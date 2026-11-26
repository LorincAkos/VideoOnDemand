using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories
{
    public class MediaAssetRepository(AppDbContext context) : IMediaAssetRepository
    {
        public async Task<MediaAssetEntity?> GetAsync(int id, CancellationToken ct)
        {
            return await context.MediaAssets
                .Include(m => m.Movie)
                .Include(m => m.Episode)
                    .ThenInclude(e => e!.Season)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<List<MediaAssetEntity>> GetRangeAsync(CancellationToken ct)
        {
            return await context.MediaAssets
                .Include(m => m.TranscodeJobs)
                .Include(m => m.Movie)
                    .ThenInclude(m => m!.TitleEntity)
                .Include(m => m.Episode)
                    .ThenInclude(e => e!.Season)
                    .ThenInclude(s => s.Series)
                    .ThenInclude(s => s.TitleEntity)
                .ToListAsync(ct);
        }

        public async Task<List<MediaAssetEntity>> GetWaitingTranscodesAsync(CancellationToken ct)
        {
            return await context.MediaAssets
                .AsNoTracking()
                .Where(m =>
                    m.Status == MediaAssetStatus.Uploaded
                    && !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == m.Id
                        && (j.Status == TranscodeStatus.Pending
                         || j.Status == TranscodeStatus.Processing)))
                .Include(m => m.Movie)
                    .ThenInclude(m => m!.TitleEntity)
                .Include(m => m.Episode)
                    .ThenInclude(e => e!.Season)
                    .ThenInclude(sea => sea.Series)
                    .ThenInclude(s => s.TitleEntity)
                .ToListAsync(ct);
        }
        public async Task UpdateAsync(CancellationToken ct)
        {
            await context.SaveChangesAsync(ct);
        }

        public async Task<bool> TryMarkAsDeletingAsync(List<int> ids, CancellationToken ct)
        {
            if (ids.Count == 0)
            {
                return true;
            }

            await using IDbContextTransaction transaction =
                await context.Database.BeginTransactionAsync(ct);

            int updated = await context.MediaAssets
                .Where(x => ids.Contains(x.Id))
                .Where(x => !x.IsDeleting &&
                            x.Status != MediaAssetStatus.Processing)
                .Where(x => !context.TranscodeJobs.Any(job =>
                    job.MediaAssetId == x.Id &&
                    (job.Status == TranscodeStatus.Pending ||
                     job.Status == TranscodeStatus.Processing)))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleting, true), ct);

            if (updated != ids.Count)
            {
                await transaction.RollbackAsync(ct);
                return false;
            }

            await transaction.CommitAsync(ct);

            return true;
        }

        public async Task MarkDeletionFailedAsync(int id, CancellationToken ct)
        {
            await context.MediaAssets
                .Where(m => m.Id == id
                    && m.IsDeleting)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.IsDeleting, false)
                    .SetProperty(m => m.Status, MediaAssetStatus.DeletionFailed), ct);
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken ct)
        {
            return await context.MediaAssets.AnyAsync(m => m.Id == id, ct);
        }
    }
}
