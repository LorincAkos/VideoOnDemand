using Application.DTOs.Transcode;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Services
{
    internal class TranscodeService(
    ITranscodeJobRepository jobRepository,
    IMediaAssetRepository mediaAssetRepository,
    IMediaFileService mediaFileService,
    HlsTranscodingService hlsTranscodingService,
    ILogger<TranscodeService> logger)
    : ITranscodeService
    {
        public async Task ProcessAsync(int jobId, CancellationToken ct)
        {
            ProcessingJobDto? job = await jobRepository.GetProcessingJobAsync(
                jobId,
                ct);

            if (job is null)
            {
                throw new InvalidOperationException(
                    $"Processing job {jobId} was not found.");
            }
            MediaAssetEntity? mediaAsset = await mediaAssetRepository.GetAsync(job.MediaAssetId, ct);
            if (mediaAsset is null)
            {
                throw new InvalidOperationException(
                    $"Media asset {job.MediaAssetId} was not found.");
            }
            try
            {
                logger.LogInformation(
                    "Starting transcode job {JobId} for asset {AssetId}.",
                    jobId,
                    job.MediaAssetId);

                mediaFileService.DeleteHls(mediaAsset);

                await hlsTranscodingService.ConvertAsync(
                    mediaAsset,
                    ct);

            }
            catch (OperationCanceledException)
                when (ct.IsCancellationRequested)
            {
                try
                {
                    mediaFileService.DeleteHls(mediaAsset);
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Failed to clean up HLS files after cancellation.");
                }
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Transcode job {JobId} failed.",
                    jobId);

                try
                {
                    mediaFileService.DeleteHls(mediaAsset);
                }
                catch (Exception cleanupEx)
                {
                    logger.LogError(
                        cleanupEx,
                        "Failed to delete HLS files for asset {AssetId}.",
                        mediaAsset.Id);
                }
                await jobRepository.FailAsync(jobId, ex.Message, ct);

                throw;
            }

            await jobRepository.CompleteAsync(jobId, ct);
            logger.LogInformation("Transcode job {JobId} completed.", jobId);
        }
    }
}
