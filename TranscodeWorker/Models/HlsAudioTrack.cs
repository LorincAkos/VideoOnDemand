namespace TranscodeWorker.Models
{
    public sealed record HlsAudioTrack(string Name, string Language, string PlaylistPath, bool IsDefault);
}
