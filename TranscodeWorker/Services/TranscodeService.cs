using Application.DTOs.Transcode;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Services
{
    internal class TranscodeService(
    ITranscodeJobRepository jobRepository,
    IVideoPathService videoPathService,
    HlsTranscodingService hlsTranscodingService,
    ILogger<TranscodeService> logger)
    : ITranscodeService
    {
        public async Task ProcessAsync(int jobId, CancellationToken cancellationToken)
        {
            ProcessingJobDto? job = await jobRepository.GetProcessingJobAsync(
                jobId,
                cancellationToken);

            if (job is null)
            {
                throw new InvalidOperationException(
                    $"Processing job {jobId} was not found.");
            }

            try
            {
                logger.LogInformation(
                    "Starting transcode job {JobId} for asset {AssetId}.",
                    jobId,
                    job.MediaAsset.Id);

                await hlsTranscodingService.ConvertAsync(
                    videoPathService.GetRawPath(job.MediaAsset.MovieId,job.MediaAsset.EpisodeId,job.MediaAsset.OriginalExtension),
                    videoPathService.GetHlsDirectory(job.MediaAsset.MovieId, job.MediaAsset.EpisodeId),
                    cancellationToken);

                await jobRepository.CompleteAsync(
                    jobId,
                    cancellationToken);

                logger.LogInformation(
                    "Transcode job {JobId} completed.",
                    jobId);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Shutdown interrupted the job.
                // Startup recovery must reconcile Processing jobs.
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Transcode job {JobId} failed.",
                    jobId);

                // Persist the error even if the original request
                // token was cancelled or otherwise unusable.
                await jobRepository.FailAsync(
                    jobId,
                    ex.Message,
                    CancellationToken.None);

                throw;
            }
        }
    }
}
