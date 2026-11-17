using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Services
{
    public class TranscodeService(
        ITranscodeJobService transcodeJobService,
        IMediaAssetRepository mediaAssetRepository,
        IMediaFileService mediaFileService,
        HlsTranscodingService hlsTranscodingService,
        ILogger<TranscodeService> logger)
        : ITranscodeService
    {
        public async Task ProcessAsync(int jobId, CancellationToken ct)
        {
            int mediaAssetId = await transcodeJobService.GetProcessingJobMediaAssetIdAsync(jobId, ct)
                ?? throw new InvalidOperationException($"Processing job {jobId} was not found.");

            MediaAssetEntity mediaAsset = await mediaAssetRepository.GetAsync(mediaAssetId, ct)
                ?? throw new InvalidOperationException($"Media asset {mediaAssetId} was not found.");

            logger.LogInformation(
                "Starting transcode job {JobId} for asset {AssetId}.",
                jobId,
                mediaAssetId);
            try
            {
                //NOTE: interupted transcode jobs go back to the queue, so delete old segments
                mediaFileService.DeleteHls(mediaAsset);

                await hlsTranscodingService.ConvertAsync(mediaAsset, ct);

            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                TryDeleteHls(mediaAsset, jobId);
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex,"Transcode job {JobId} failed.", jobId);
                TryDeleteHls(mediaAsset, jobId);
                await transcodeJobService.FailAsync(jobId, ex.Message, ct);

                throw;
            }

            await transcodeJobService.CompleteAsync(jobId, ct);
            logger.LogInformation("Transcode job {JobId} completed.", jobId);
        }


        private void TryDeleteHls(MediaAssetEntity mediaAsset, int jobId)
        {
            try
            {
                mediaFileService.DeleteHls(mediaAsset);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Failed to clean up HLS files for job {JobId}, asset {AssetId}.",
                    jobId, mediaAsset.Id);
            }
        }
    }
}
