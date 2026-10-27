using Application.DTOs.Transcode;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ITranscodeJobRepository
    {
        Task<int?> QueueForcedAsync(
        int mediaAssetId,
        CancellationToken cancellationToken);

        Task<int?> ClaimNextForcedAsync(
            CancellationToken cancellationToken);

        Task<int?> ClaimNextScheduledAsync(
            CancellationToken cancellationToken);

        Task<ProcessingJobDto?> GetProcessingJobAsync(
            int jobId,
            CancellationToken cancellationToken);

        Task CompleteAsync(
            int jobId,
            CancellationToken cancellationToken);

        Task FailAsync(
            int jobId,
            string errorMessage,
            CancellationToken cancellationToken);

        Task<List<TranscodeJobEntity>> GetJobsByMediaAssetIdAsync(int id);
        Task<List<TranscodeJobEntity>> GetActivejobsAsync();

        Task<int> RecoverInterruptedJobsAsync();
    }
}
