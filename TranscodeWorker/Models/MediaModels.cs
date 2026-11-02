using System;
using System.Collections.Generic;
using System.Text;

namespace TranscodeWorker.Models
{
    public sealed record VideoSource(int StreamIndex, int Width, int Height);
    public sealed record AudioSource(int StreamIndex, string Language, string Name);
    public sealed record MediaMetadata(VideoSource? Video, IReadOnlyList<AudioSource> AudioTracks, double Duration);
    public sealed record VideoRendition(string Name, int Width, int Height, int BitrateKbps, int MaxRateKbps, int BufferKbps);
    public sealed record HlsAudioTrack(string Name, string Language, string PlaylistPath, bool IsDefault);
}
