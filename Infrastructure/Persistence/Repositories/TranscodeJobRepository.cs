using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories
{
    public class TranscodeJobRepository(AppDbContext context) : ITranscodeJobRepository

    {
        public async Task<int?> QueueForcedAsync(TranscodeJobEntity entity, CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            bool eligible = await context.MediaAssets
                .AnyAsync(m =>
                    m.Id == entity.MediaAssetId
                    && !m.IsDeleting
                    && (m.Status == MediaAssetStatus.Uploaded || m.Status == MediaAssetStatus.Error)
                    && !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == m.Id
                        && (j.Status == TranscodeStatus.Pending || j.Status == TranscodeStatus.Processing)), ct);

            if (!eligible)
            {
                return null;
            }

            context.TranscodeJobs.Add(entity);
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return entity.Id;
        }

        public async Task<int?> ClaimNextForcedAsync(CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            TranscodeJobEntity? job = await context.TranscodeJobs
                .Where(j =>
                    j.IsForced
                    && j.Status == TranscodeStatus.Pending
                    && !j.MediaAsset.IsDeleting
                    && (j.MediaAsset.Status == MediaAssetStatus.Uploaded || j.MediaAsset.Status == MediaAssetStatus.Error))
                .OrderBy(j => j.CreatedAt)
                .ThenBy(j => j.Id)
                .FirstOrDefaultAsync(ct);

            if (job is null)
            {
                return null;
            }

            int updated = await context.MediaAssets
                .Where(m =>
                    m.Id == job.MediaAssetId
                    && !m.IsDeleting
                    && (m.Status == MediaAssetStatus.Uploaded || m.Status == MediaAssetStatus.Error))
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(m => m.Status, MediaAssetStatus.Processing), ct);

            if (updated != 1)
            {
                return null;
            }

            job.Status = TranscodeStatus.Processing;
            job.StartedAt = DateTime.UtcNow;

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return job.Id;
        }

        public async Task<int?> ClaimNextScheduledAsync(CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            MediaAssetEntity? asset = await context.MediaAssets
                .Where(m =>
                    m.Status == MediaAssetStatus.Uploaded
                    && !m.IsDeleting
                    && !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == m.Id
                        && (j.Status == TranscodeStatus.Pending || j.Status == TranscodeStatus.Processing)))
                .OrderBy(m => m.Id)
                .FirstOrDefaultAsync(ct);

            if (asset is null)
            {
                return null;
            }

            int updated = await context.MediaAssets
                .Where(m =>
                    m.Id == asset.Id
                    && m.Status == MediaAssetStatus.Uploaded
                    && !m.IsDeleting
                    && !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == m.Id
                        && (j.Status == TranscodeStatus.Pending || j.Status == TranscodeStatus.Processing)))
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(m => m.Status, MediaAssetStatus.Processing), ct);

            if (updated != 1)
            {
                return null;
            }

            TranscodeJobEntity job = new()
            {
                MediaAssetId = asset.Id,
                IsForced = false,
                Status = TranscodeStatus.Processing,
                CreatedAt = DateTime.UtcNow,
                StartedAt = DateTime.UtcNow,
            };

            context.TranscodeJobs.Add(job);

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return job.Id;
        }

        public async Task<int?> GetProcessingJobMediaAssetIdAsync(int jobId, CancellationToken ct)
        {
            return await context.TranscodeJobs
                .AsNoTracking()
                .Where(j =>
                    j.Id == jobId
                    && j.Status == TranscodeStatus.Processing)
                .Select(j => j.MediaAssetId)
                .SingleAsync(ct);
        }

        public async Task CompleteAsync(int jobId, CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            TranscodeJobEntity job = await context.TranscodeJobs
                .SingleAsync(j =>
                    j.Id == jobId
                    && j.Status == TranscodeStatus.Processing, ct);

            MediaAssetEntity asset = await context.MediaAssets
                .SingleAsync(m => m.Id == job.MediaAssetId, ct);

            job.Status = TranscodeStatus.Completed;
            job.CompletedAt = DateTime.UtcNow;

            asset.Status = MediaAssetStatus.Ready;

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }

        public async Task FailAsync(int jobId, string errorMessage, CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            TranscodeJobEntity job = await context.TranscodeJobs
                .SingleAsync(j =>
                    j.Id == jobId
                    && j.Status == TranscodeStatus.Processing, ct);

            MediaAssetEntity asset = await context.MediaAssets
                .SingleAsync(a => a.Id == job.MediaAssetId, ct);

            job.Status = TranscodeStatus.Error;
            job.CompletedAt = DateTime.UtcNow;
            job.ErrorMessage = errorMessage;

            asset.Status = MediaAssetStatus.Error;

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }

        public async Task<List<TranscodeJobEntity>> GetJobsByMediaAssetIdAsync(int id, CancellationToken ct)
        {
            return await context.TranscodeJobs
                .Where(j => j.MediaAssetId == id)
                .ToListAsync(ct);
        }

        public async Task<List<TranscodeJobEntity>> GetActiveTranscodesAsync(CancellationToken ct)
        {
            return await context.TranscodeJobs
                .AsNoTracking()
                .Where(j => (j.Status == TranscodeStatus.Pending || j.Status == TranscodeStatus.Processing))
                .Include(j => j.MediaAsset)

                .Include(j => j.MediaAsset.Movie)
                    .ThenInclude(m => m!.TitleEntity)
                .Include(j => j.MediaAsset.Episode)
                    .ThenInclude(e => e!.Season)
                    .ThenInclude(sea => sea.Series)
                    .ThenInclude(s => s.TitleEntity)
                .ToListAsync(ct);
        }

        public async Task<int> RecoverInterruptedJobsAsync(CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            List<TranscodeJobEntity> interruptedJobs = await context.TranscodeJobs
                .Where(j => j.Status == TranscodeStatus.Processing)
                .ToListAsync(ct);

            if (interruptedJobs.Count == 0)
            {
                return 0;
            }

            List<int> assetIds = [.. interruptedJobs
                .Select(j => j.MediaAssetId)
                .Distinct()];

            await context.MediaAssets
                .Where(m =>
                    assetIds.Contains(m.Id)
                    && m.Status == MediaAssetStatus.Processing)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(m => m.Status, MediaAssetStatus.Uploaded), ct);

            foreach (TranscodeJobEntity job in interruptedJobs)
            {
                job.Status = TranscodeStatus.Error;
                job.CompletedAt = DateTime.UtcNow;
                job.ErrorMessage = "Worker interrupted during transcoding.";

                if (job.IsForced)
                {

                    context.TranscodeJobs.Add(new TranscodeJobEntity
                    {
                        MediaAssetId = job.MediaAssetId,
                        IsForced = true,
                        Status = TranscodeStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return interruptedJobs.Count;
        }

        public async Task InterruptAsync(int jobId, string errorMessage, CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            TranscodeJobEntity? job = await context.TranscodeJobs
                .SingleOrDefaultAsync(j =>
                    j.Id == jobId 
                    &&j.Status == TranscodeStatus.Processing, ct);

            if (job == null)
            {
                return;
            }

            await context.MediaAssets
                .Where(m =>
                    m.Id == job.MediaAssetId 
                    && m.Status == MediaAssetStatus.Processing)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(m => m.Status, MediaAssetStatus.Uploaded), ct);

            job.Status = TranscodeStatus.Error;
            job.CompletedAt = DateTime.UtcNow;
            job.ErrorMessage = errorMessage;

            await context.SaveChangesAsync(ct);

            if (job.IsForced)
            {
                context.TranscodeJobs.Add(new TranscodeJobEntity
                {
                    MediaAssetId = job.MediaAssetId,
                    IsForced = true,
                    Status = TranscodeStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                });

                await context.SaveChangesAsync(ct);
            }

            await transaction.CommitAsync(ct);
        }

        public async Task RemoveByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct)
        {
            List<TranscodeJobEntity> entities = await context.TranscodeJobs.Where(s => s.MediaAssetId == mediaAssetId).ToListAsync(ct);

            context.TranscodeJobs.RemoveRange(entities);

        }
    }
}
