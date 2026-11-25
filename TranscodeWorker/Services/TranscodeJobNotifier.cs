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
            if (semaphore.CurrentCount == 0)
            {
                try
                {
                    semaphore.Release();
                }
                catch (SemaphoreFullException)
                {
                    throw;
                }
            }
        }

        public async Task WaitAsync(CancellationToken ct)
        {
            await semaphore.WaitAsync(
                TimeSpan.FromSeconds(60),
                ct);
        }
        public void Dispose()
        {
            semaphore.Dispose();
        }
    }
}
