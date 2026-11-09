using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ITranscodeJobService
    {
        Task<int?> QueueForcedAsync(int mediaAssetId, CancellationToken ct);
        Task<int?> ClaimNextForcedAsync(CancellationToken ct);
        Task<int?> ClaimNextScheduledAsync(CancellationToken ct);
        Task<int?> GetProcessingJobMediaAssetIdAsync(int jobId, CancellationToken ct);
        Task CompleteAsync(int jobId, CancellationToken ct);
        Task FailAsync(int jobId, string errorMessage, CancellationToken ct);
        Task<List<TranscodeJobDto>> GetRangeByMediaAssetId(int id, CancellationToken ct);
        Task<List<TranscodeQueueDto>> GetTranscodeQueueAsync(CancellationToken ct);
        Task<int> RecoverInterruptedJobsAsync(CancellationToken ct);
    }
}
