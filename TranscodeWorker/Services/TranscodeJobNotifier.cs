using System;
using System.Collections.Generic;
using System.Text;

namespace TranscodeWorker.Services
{
    public class TranscodeJobNotifier : IDisposable
    {
        private readonly SemaphoreSlim semaphore = new(0, 1);
        public void Notify()
        {
            // Multiple notifications can be combined into one wake-up.
            if (semaphore.CurrentCount == 0)
            {
                try
                {
                    semaphore.Release();
                }
                catch (SemaphoreFullException)
                {
                    // Another caller has already signalled.
                }
            }
        }

        public async Task WaitAsync(CancellationToken cancellationToken)
        {
            // Wake on notification, or after 60 seconds.
            await semaphore.WaitAsync(
                TimeSpan.FromSeconds(60),
                cancellationToken);
        }
        public void Dispose()
        {
            semaphore.Dispose();
        }
    }
}
