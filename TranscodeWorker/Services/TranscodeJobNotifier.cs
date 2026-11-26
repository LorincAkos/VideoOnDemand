using Microsoft.Extensions.Options;
using TranscodeWorker.Options;

namespace TranscodeWorker.Services
{
    public class TranscodeJobNotifier(IOptions<TranscodeOptions> options) : IDisposable
    {
        private readonly SemaphoreSlim semaphore = new(0, 1);
        private readonly TimeSpan recoveryInterval = TimeSpan.FromSeconds(options.Value.RecoveryIntervalSeconds);
        public void Notify()
        {
            try
            {
                semaphore.Release();
            }
            catch (SemaphoreFullException)
            {
                // A notification is already pending, so no additional signal is needed.
            }

        }

        public async Task WaitAsync(CancellationToken ct)
        {
            await semaphore.WaitAsync(recoveryInterval, ct);
        }
        public void Dispose()
        {
            semaphore.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
