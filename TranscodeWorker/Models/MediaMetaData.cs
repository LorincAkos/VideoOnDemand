namespace TranscodeWorker.Models
{
    public sealed record MediaMetadata(VideoSource? Video, List<AudioSource> AudioTracks, double Duration);
}
