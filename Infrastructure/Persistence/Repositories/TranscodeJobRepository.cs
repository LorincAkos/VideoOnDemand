using Application.DTOs.Transcode;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories
{
    public class TranscodeJobRepository(AppDbContext context) : ITranscodeJobRepository

    {
        public async Task<int?> QueueForcedAsync(
        int mediaAssetId,
        CancellationToken ct)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            bool eligible = await context.MediaAssets
                .AnyAsync(m =>
                   m.Id == mediaAssetId &&
                   !m.IsDeleting &&
                   (m.Status == MediaAssetStatus.Uploaded ||
                    m.Status == MediaAssetStatus.Error) &&
                   !context.TranscodeJobs.Any(j =>
                       j.MediaAssetId == m.Id &&
                       (j.Status == TranscodeStatus.Pending ||
                        j.Status == TranscodeStatus.Processing)), ct);

            if (!eligible)
                return null;

            TranscodeJobEntity job = new()
            {
                MediaAssetId = mediaAssetId,
                IsForced = true,
                Status = TranscodeStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            context.TranscodeJobs.Add(job);
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return job.Id;
        }

        public async Task<int?> ClaimNextForcedAsync(
            CancellationToken ct)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            TranscodeJobEntity? job = await context.TranscodeJobs
                .Where(j =>
                    j.IsForced &&
                    j.Status == TranscodeStatus.Pending &&
                    !j.MediaAsset.IsDeleting &&
                    (j.MediaAsset.Status == MediaAssetStatus.Uploaded ||
                     j.MediaAsset.Status == MediaAssetStatus.Error))
                .OrderBy(j => j.CreatedAt)
                .ThenBy(j => j.Id)
                .FirstOrDefaultAsync(ct);

            if (job is null)
                return null;

            int updated = await context.MediaAssets
                .Where(m =>
                    m.Id == job.MediaAssetId &&
                    !m.IsDeleting &&
                    (m.Status == MediaAssetStatus.Uploaded ||
                     m.Status == MediaAssetStatus.Error))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(
                        m => m.Status,
                        MediaAssetStatus.Processing), ct);

            if (updated != 1)
                return null;

            job.Status = TranscodeStatus.Processing;
            job.StartedAt = DateTime.UtcNow;

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return job.Id;
        }

        public async Task<int?> ClaimNextScheduledAsync(
            CancellationToken ct)
        {
            await using IDbContextTransaction transaction =
                await context.Database.BeginTransactionAsync(ct);

            MediaAssetEntity? asset = await context.MediaAssets
                .Where(m =>
                    m.Status == MediaAssetStatus.Uploaded &&
                    !m.IsDeleting &&
                    !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == m.Id &&
                        (j.Status == TranscodeStatus.Pending ||
                         j.Status == TranscodeStatus.Processing)))
                .OrderBy(m => m.Id)
                .FirstOrDefaultAsync(ct);

            if (asset is null)
                return null;

            int updated = await context.MediaAssets
                .Where(m =>
                    m.Id == asset.Id &&
                    m.Status == MediaAssetStatus.Uploaded &&
                    !m.IsDeleting &&
                    !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == m.Id &&
                        (j.Status == TranscodeStatus.Pending ||
                         j.Status == TranscodeStatus.Processing)))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(
                        m => m.Status,
                        MediaAssetStatus.Processing), ct);

            if (updated != 1)
                return null;

            TranscodeJobEntity job = new()
            {
                MediaAssetId = asset.Id,
                IsForced = false,
                Status = TranscodeStatus.Processing,
                CreatedAt = DateTime.UtcNow,
                StartedAt = DateTime.UtcNow
            };

            context.TranscodeJobs.Add(job);

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return job.Id;
        }

        public Task<ProcessingJobDto?> GetProcessingJobAsync(
            int jobId,
            CancellationToken ct)
        {
            return context.TranscodeJobs
                .AsNoTracking()
                .Where(j =>
                    j.Id == jobId &&
                    j.Status == TranscodeStatus.Processing)
                .Select(j => new ProcessingJobDto
                {
                    Id = j.Id,
                    MediaAssetId = j.MediaAssetId,
                })
                .FirstOrDefaultAsync(ct);
        }

        public async Task CompleteAsync(
            int jobId,
            CancellationToken ct)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            var job = await context.TranscodeJobs
                .SingleAsync(j =>
                    j.Id == jobId &&
                    j.Status == TranscodeStatus.Processing, ct);

            var asset = await context.MediaAssets
                .SingleAsync(a => a.Id == job.MediaAssetId, ct);

            job.Status = TranscodeStatus.Completed;
            job.CompletedAt = DateTime.UtcNow;

            asset.Status = MediaAssetStatus.Ready;

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }

        public async Task FailAsync(
            int jobId,
            string errorMessage,
            CancellationToken ct)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            var job = await context.TranscodeJobs
                .SingleAsync(j =>
                    j.Id == jobId &&
                    j.Status == TranscodeStatus.Processing, ct);

            var asset = await context.MediaAssets
                .SingleAsync(a => a.Id == job.MediaAssetId, ct);

            job.Status = TranscodeStatus.Error;
            job.CompletedAt = DateTime.UtcNow;
            job.ErrorMessage = errorMessage;

            asset.Status = MediaAssetStatus.Error;

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }

        public async Task<List<TranscodeJobEntity>> GetJobsByMediaAssetIdAsync(int id)
        {
            return await context.TranscodeJobs
                .Where(j => j.MediaAssetId == id)
                .ToListAsync();
        }

        public async Task<List<TranscodeJobEntity>> GetActivejobsAsync()
        {
            return await context.TranscodeJobs
                .AsNoTracking()
                .Where(j => (j.Status == TranscodeStatus.Pending || j.Status == TranscodeStatus.Processing))
                .Include(j => j.MediaAsset)

                .Include(j => j.MediaAsset.Movie)
                    .ThenInclude(m => m.TitleEntity)
                .Include(j => j.MediaAsset.Episode)
                    .ThenInclude(e => e.Season)
                    .ThenInclude(sea => sea.Series)
                    .ThenInclude(s => s.TitleEntity)
                .ToListAsync();
        }

        public async Task<int> RecoverInterruptedJobsAsync()
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            List<TranscodeJobEntity> interruptedJobs = await context.TranscodeJobs
                .Where(j => j.Status == TranscodeStatus.Processing)
                .ToListAsync();

            if (interruptedJobs.Count == 0)
                return 0;

            List<int> assetIds = [.. interruptedJobs
                .Select(j => j.MediaAssetId)
                .Distinct()];

            await context.MediaAssets
                .Where(m =>
                    assetIds.Contains(m.Id) &&
                    m.Status == MediaAssetStatus.Processing)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(m => m.Status, MediaAssetStatus.Uploaded));

            foreach (TranscodeJobEntity job in interruptedJobs)
            {
                if (job.IsForced)
                {
                    job.Status = TranscodeStatus.Error;
                    job.CompletedAt = DateTime.Now;
                    job.ErrorMessage = "Worker interrupted during transcoding.";

                    context.TranscodeJobs.Add(new TranscodeJobEntity
                    {
                        MediaAssetId = job.MediaAssetId,
                        IsForced = true,
                        Status = TranscodeStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    job.Status = TranscodeStatus.Error;
                    job.CompletedAt = DateTime.Now;
                    job.ErrorMessage = "Worker interrupted during transcoding.";
                }
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return interruptedJobs.Count;
        }
    }
}
