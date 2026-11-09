using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Workers
{
    public class ScheduledTranscodeWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<ScheduledTranscodeWorker> logger)
    : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromHours(12);

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            logger.LogInformation(
                "Scheduled transcode worker started.");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    await ProcessBatchAsync(stoppingToken);

                    logger.LogInformation(
                        "Next scheduled scan in {Hours} hours.",
                        Interval.TotalHours);

                    await Task.Delay(Interval, stoppingToken);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation(
                    "Scheduled transcode worker stopping.");
            }
        }

        private async Task ProcessBatchAsync(
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Starting scheduled transcode scan.");

            while (!cancellationToken.IsCancellationRequested)
            {
                // Create a new DI scope for each video.
                using var scope = scopeFactory.CreateScope();

                ITranscodeJobService transcodeJobService = scope.ServiceProvider
                    .GetRequiredService<ITranscodeJobService>();

                ITranscodeService transcodeService = scope.ServiceProvider
                    .GetRequiredService<ITranscodeService>();

                // Find the next eligible Uploaded media asset,
                // create its job and atomically claim it.
                int? jobId = await transcodeJobService.ClaimNextScheduledAsync(cancellationToken);

                if (jobId is null)
                    break;

                try
                {
                    logger.LogInformation(
                        "Processing scheduled transcode job {JobId}.",
                        jobId);

                    await transcodeService.ProcessAsync(
                        jobId.Value,
                        cancellationToken);

                    logger.LogInformation(
                        "Scheduled transcode job {JobId} completed.",
                        jobId);
                }
                catch (OperationCanceledException)
                    when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Scheduled transcode job {JobId} failed.",
                        jobId);

                    // TranscodeService handles updating the
                    // job and media asset statuses to Failed/Error.
                    // Continue processing the remaining videos.
                }
            }

            logger.LogInformation(
                "Scheduled transcode scan finished.");
        }
    }
}
