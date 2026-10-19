using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker
{
    internal class ForcedTranscodeRunner(
    IServiceScopeFactory scopeFactory,
    TranscodeExecutionTracker tracker,
    ILogger<ForcedTranscodeRunner> logger)
    : IHostedService
    {
        private readonly ConcurrentDictionary<int, Task> _tasks = new();

        private readonly CancellationTokenSource _shutdown = new();

        public bool Start(int mediaAssetId)
        {
            if (!tracker.TryStart(mediaAssetId))
                return false;

            try
            {
                var task = Task.Run(
                    () => ExecuteAsync(mediaAssetId, _shutdown.Token));

                _tasks[mediaAssetId] = task;

                return true;
            }
            catch
            {
                tracker.Complete(mediaAssetId);
                throw;
            }
        }

        private async Task ExecuteAsync(
            int mediaAssetId,
            CancellationToken cancellationToken)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();

                var service = scope.ServiceProvider
                    .GetRequiredService<ITranscodeService>();

                await service.ExecuteSingleAsync(
                    mediaAssetId,
                    true,
                    cancellationToken);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                logger.LogInformation(
                    "Forced transcoding cancelled for {Id}",
                    mediaAssetId);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Forced transcoding failed for {Id}",
                    mediaAssetId);
            }
            finally
            {
                _tasks.TryRemove(mediaAssetId, out _);
                tracker.Complete(mediaAssetId);
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
            => Task.CompletedTask;

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _shutdown.Cancel();

            try
            {
                await Task.WhenAll(_tasks.Values)
                    .WaitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                logger.LogWarning(
                    "Shutdown timed out while transcoding.");
            }
        }
    }
}
