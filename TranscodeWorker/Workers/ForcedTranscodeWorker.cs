using Application.Interfaces.Services;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using TranscodeWorker.Options;
using TranscodeWorker.Services;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Workers
{
    public sealed class ForcedTranscodeWorker(
    IServiceScopeFactory scopeFactory,
    TranscodeJobNotifier notifier,
    ILogger<ForcedTranscodeWorker> logger,
    IOptions<TranscodeOptions> options)
    : BackgroundService
    {
        private readonly int maxParallelForcedJobs = options.Value.MaxParallelForcedJobs;

        private readonly ConcurrentDictionary<int, Task> runningJobs = new();

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("Forced transcode worker started.");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    await StartAvailableJobsAsync(stoppingToken);

                    await notifier.WaitAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Forced transcode worker stopping.");
            }
            finally
            {
                await Task.WhenAll(runningJobs.Values);
            }
        }

        private async Task StartAvailableJobsAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && runningJobs.Count < maxParallelForcedJobs)
            {
                await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();

                ITranscodeJobService transcodeJobService =
                    scope.ServiceProvider.GetRequiredService<ITranscodeJobService>();

                int? claimedJobId = await transcodeJobService.ClaimNextForcedAsync(ct);


                if (claimedJobId is not int jobId)
                    return;

                TaskCompletionSource completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

                runningJobs[jobId] = completion.Task;

                _ = ExecuteTrackedJobAsync(
                    jobId,
                    completion,
                    ct);
            }
        }

        private async Task ExecuteTrackedJobAsync(int jobId, TaskCompletionSource completion, CancellationToken ct)
        {
            try
            {
                await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();

                ITranscodeService transcodeService = scope.ServiceProvider
                    .GetRequiredService<ITranscodeService>();

                logger.LogInformation(
                    "Starting forced transcode job {JobId}.",
                    jobId);

                await transcodeService.ProcessAsync(jobId, ct);

                logger.LogInformation(
                    "Forced transcode job {JobId} completed.",
                    jobId);
            }
            catch (OperationCanceledException)
                when (ct.IsCancellationRequested)
            {
                logger.LogInformation(
                    "Forced transcode job {JobId} cancelled during shutdown.",
                    jobId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Forced transcode job {JobId} failed.",
                    jobId);
            }
            finally
            {
                runningJobs.TryRemove(jobId, out _);

                completion.TrySetResult();

                notifier.Notify();
            }
        }
    }
}
