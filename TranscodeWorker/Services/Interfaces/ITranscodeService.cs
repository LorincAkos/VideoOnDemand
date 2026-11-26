namespace TranscodeWorker.Services.Interfaces
{
    internal interface ITranscodeService
    {
        Task ProcessAsync(int jobId, CancellationToken ct);
    }
}
