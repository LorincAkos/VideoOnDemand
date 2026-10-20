using Application.DTOs.Transcode;
using Application.Enums;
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

            var eligible = await context.MediaAssets
                .AnyAsync(a =>
                    a.Id == mediaAssetId &&
                    (a.Status == MediaAssetStatus.Uploaded ||
                     a.Status == MediaAssetStatus.Error), ct);

            var active = await context.TranscodeJobs
                .AnyAsync(j =>
                    j.MediaAssetId == mediaAssetId &&
                    (j.Status == TranscodeStatus.Pending ||
                     j.Status == TranscodeStatus.Processing), ct);

            if (!eligible || active)
                return null;

            var job = new TranscodeJobEntity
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

            var job = await context.TranscodeJobs
                .Where(j =>
                    j.IsForced &&
                    j.Status == TranscodeStatus.Pending)
                .OrderBy(j => j.CreatedAt)
                .ThenBy(j => j.Id)
                .FirstOrDefaultAsync(ct);

            if (job is null)
                return null;

            var updated = await context.MediaAssets
                .Where(a =>
                    a.Id == job.MediaAssetId &&
                    (a.Status == MediaAssetStatus.Uploaded ||
                     a.Status == MediaAssetStatus.Error))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(
                        a => a.Status,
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
                .Where(a =>
                    a.Status == MediaAssetStatus.Uploaded &&
                    !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == a.Id &&
                        (j.Status == TranscodeStatus.Pending ||
                         j.Status == TranscodeStatus.Processing)))
                .OrderBy(a => a.Id)
                .FirstOrDefaultAsync(ct);

            if (asset is null)
                return null;

            int updated = await context.MediaAssets
                .Where(a =>
                    a.Id == asset.Id &&
                    a.Status == MediaAssetStatus.Uploaded &&
                    !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == a.Id &&
                        (j.Status == TranscodeStatus.Pending ||
                         j.Status == TranscodeStatus.Processing)))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(
                        a => a.Status,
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
                    MediaAsset = new()
                    {
                        Id = j.MediaAsset.Id,
                        MovieId = j.MediaAsset.MovieId,
                        EpisodeId = j.MediaAsset.EpisodeId,
                        OriginalExtension = j.MediaAsset.OriginalExtension,
                        Status = j.MediaAsset.Status,
                    }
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

        public async Task<IReadOnlyList<TranscodeJobDto>> GetJobsAsync(
            CancellationToken ct)
        {
            return await context.TranscodeJobs
                .AsNoTracking()
                .OrderByDescending(j => j.CreatedAt)
                .Select(j => new TranscodeJobDto
                {
                    Id = j.Id,
                    MediaAssetId = j.MediaAssetId,
                    Status = j.Status,
                    IsForced = j.IsForced,
                    CreatedAt = j.CreatedAt,
                    StartedAt = j.StartedAt,
                    CompletedAt = j.CompletedAt,
                    ErrorMessage = j.ErrorMessage
                })
                .Take(100)
                .ToListAsync(ct);
        }
    }
}
