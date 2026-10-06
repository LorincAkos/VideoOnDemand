using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoConverteerWithfmp4.Models
{
    /// <summary>
    /// Information about the input video stream.
    /// </summary>
    public sealed record VideoSourceMetadata(
        int StreamIndex,
        int Width,
        int Height,
        double FrameRate,
        TimeSpan Duration);

    /// <summary>
    /// Information about one audio stream contained in the input file.
    /// Language and Name come from container metadata when available.
    /// </summary>
    public sealed record AudioSourceMetadata(
        int StreamIndex,
        string Codec,
        string Name,
        string Language,
        int Channels,
        int SampleRate,
        TimeSpan Duration,
        bool LanguageWasDetected);

    /// <summary>
    /// Complete information discovered by ffprobe.
    /// </summary>
    public sealed record MediaMetadata(
        VideoSourceMetadata? Video,
        IReadOnlyList<AudioSourceMetadata> AudioTracks,
        TimeSpan Duration);
}
