using Application.Interfaces.Repositories;
using System.Collections.Concurrent;
using TranscodeWorker.Services;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Workers
{
    public sealed class ForcedTranscodeWorker(
    IServiceScopeFactory scopeFactory,
    TranscodeJobNotifier notifier,
    ILogger<ForcedTranscodeWorker> logger)
    : BackgroundService
    {
        private const int MaxParallelJobs = 2;

        private readonly ConcurrentDictionary<int, Task> runningJobs = new();

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            logger.LogInformation("Forced transcode worker started.");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    // Check for pending jobs on startup and after wake-ups.
                    await StartAvailableJobsAsync(stoppingToken);

                    // Wake on notification or after 60 seconds.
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
                // Wait for tracked jobs to finish their shutdown cleanup.
                await Task.WhenAll(runningJobs.Values);
            }
        }

        private async Task StartAvailableJobsAsync(
            CancellationToken cancellationToken)
        {
            while (runningJobs.Count < MaxParallelJobs)
            {
                int? jobId;

                // Create a scope for the repository operation.
                using (var scope = scopeFactory.CreateScope())
                {
                    var repository = scope.ServiceProvider
                        .GetRequiredService<ITranscodeJobRepository>();

                    // Atomically claim the oldest Pending forced job.
                    jobId = await repository.ClaimNextForcedAsync(
                        cancellationToken);
                }

                if (jobId is null)
                    return;

                // Register the task BEFORE starting the conversion.
                var completion = new TaskCompletionSource(
                    TaskCreationOptions.RunContinuationsAsynchronously);

                runningJobs[jobId.Value] = completion.Task;

                _ = ExecuteTrackedJobAsync(
                    jobId.Value,
                    completion,
                    cancellationToken);
            }
        }

        private async Task ExecuteTrackedJobAsync(
            int jobId,
            TaskCompletionSource completion,
            CancellationToken cancellationToken)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();

                var transcodeService = scope.ServiceProvider
                    .GetRequiredService<ITranscodeService>();

                logger.LogInformation(
                    "Starting forced transcode job {JobId}.",
                    jobId);

                await transcodeService.ProcessAsync(
                    jobId,
                    cancellationToken);

                logger.LogInformation(
                    "Forced transcode job {JobId} completed.",
                    jobId);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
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

                // TranscodeService is responsible for persisting
                // the Failed status in the database.
            }
            finally
            {
                // Release the processing slot.
                runningJobs.TryRemove(jobId, out _);

                // Signal completion for graceful shutdown.
                completion.TrySetResult();

                // Immediately check for another pending job.
                notifier.Notify();
            }
        }
    }
}
