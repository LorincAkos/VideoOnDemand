using Application.Interfaces.Services;
using Microsoft.Extensions.Options;
using TranscodeWorker.Options;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Workers
{
    public class ScheduledTranscodeWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<ScheduledTranscodeWorker> logger,
        IOptions<TranscodeOptions> options)
        : BackgroundService
    {
        private readonly TimeSpan interval = TimeSpan.FromHours(options.Value.ScheduledIntervalHours);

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
                        interval.TotalHours);

                    await Task.Delay(interval, stoppingToken);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation(
                    "Scheduled transcode worker stopping.");
            }
        }

        private async Task ProcessBatchAsync(CancellationToken ct)
        {
            logger.LogInformation(
                "Starting scheduled transcode scan.");

            while (!ct.IsCancellationRequested)
            {
                await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();

                ITranscodeJobService transcodeJobService = scope.ServiceProvider
                    .GetRequiredService<ITranscodeJobService>();

                int? claimedJobId = await transcodeJobService.ClaimNextScheduledAsync(ct);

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
                        ct);

                    logger.LogInformation(
                        "Scheduled transcode job {JobId} completed.",
                        jobId);
                }
                catch (Exception ex) when (
                    ex is not OperationCanceledException ||
                    !ct.IsCancellationRequested)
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
