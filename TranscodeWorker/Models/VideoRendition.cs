namespace TranscodeWorker.Models
{
    public sealed record VideoRendition(string Name, int Width, int Height, int BitrateKbps, int MaxRateKbps, int BufferKbps);
}
