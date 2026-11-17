using Application.Interfaces.Services;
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

        private async Task ProcessBatchAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Starting scheduled transcode scan.");

            while (!cancellationToken.IsCancellationRequested)
            {
                // Create a new DI scope for each video.
                await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();

                ITranscodeJobService transcodeJobService = scope.ServiceProvider
                    .GetRequiredService<ITranscodeJobService>();


                // Find the next eligible Uploaded media asset,
                // create its job and atomically claim it.
                int? claimedJobId = await transcodeJobService.ClaimNextScheduledAsync(cancellationToken);

                if (claimedJobId is not int jobId)
                {
                    break;
                }

                ITranscodeService transcodeService = scope.ServiceProvider
                    .GetRequiredService<ITranscodeService>();

                try
                {
                    logger.LogInformation(
                        "Processing scheduled transcode job {JobId}.",
                        jobId);

                    await transcodeService.ProcessAsync(
                        jobId,
                        cancellationToken);

                    logger.LogInformation(
                        "Scheduled transcode job {JobId} completed.",
                        jobId);
                }
                catch (Exception ex) when (
                    ex is not OperationCanceledException ||
                    !cancellationToken.IsCancellationRequested)
                {
                    logger.LogError(
                        ex, "Scheduled transcode job {JobId} failed.", jobId);
                }
            }

            logger.LogInformation(
                "Scheduled transcode scan finished.");
        }
    }
}
