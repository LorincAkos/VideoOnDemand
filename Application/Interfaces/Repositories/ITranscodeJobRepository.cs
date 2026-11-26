using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITranscodeJobRepository
    {
        Task<int?> QueueForcedAsync(TranscodeJobEntity entity, CancellationToken ct);
        Task<int?> ClaimNextForcedAsync(CancellationToken ct);
        Task<int?> ClaimNextScheduledAsync(CancellationToken ct);
        Task<int?> GetProcessingJobMediaAssetIdAsync(int jobId, CancellationToken ct);
        Task CompleteAsync(int jobId, CancellationToken ct);
        Task FailAsync(int jobId, string errorMessage, CancellationToken ct);
        Task<List<TranscodeJobEntity>> GetJobsByMediaAssetIdAsync(int id, CancellationToken ct);
        Task<List<TranscodeJobEntity>> GetActiveTranscodesAsync(CancellationToken ct);
        Task<int> RecoverInterruptedJobsAsync(CancellationToken ct);
        Task InterruptAsync(int jobId, string errorMessage, CancellationToken ct);
        Task RemoveByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct);
    }
}
