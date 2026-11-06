using Application.DTOs.Transcode;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITranscodeJobRepository
    {
        Task<int?> QueueForcedAsync(int mediaAssetId, CancellationToken ct);
        Task<int?> ClaimNextForcedAsync(CancellationToken ct);
        Task<int?> ClaimNextScheduledAsync(CancellationToken ct);
        Task<ProcessingJobDto?> GetProcessingJobAsync(int jobId, CancellationToken ct);
        Task CompleteAsync(int jobId, CancellationToken ct);
        Task FailAsync(int jobId, string errorMessage, CancellationToken ct);
        Task<List<TranscodeJobEntity>> GetJobsByMediaAssetIdAsync(int id, CancellationToken ct);
        Task<List<TranscodeJobEntity>> GetActivejobsAsync(CancellationToken ct);
        Task<int> RecoverInterruptedJobsAsync(CancellationToken ct);
    }
}
