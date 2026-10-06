using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoConverteerWithfmp4.Models
{
    /// <summary>
    /// One generated HLS video rendition.
    /// </summary>
    public sealed record HlsVideoVariant(
        string Name,
        string PlaylistPath,
        int Bandwidth,
        int AverageBandwidth,
        int Width,
        int Height,
        string VideoCodec);

    /// <summary>
    /// One generated independent HLS audio rendition.
    /// </summary>
    public sealed record HlsAudioTrack(
        string Id,
        string Name,
        string Language,
        string PlaylistPath,
        int Bandwidth,
        bool IsDefault,
        int Channels);

    /// <summary>
    /// Persistent description of the complete HLS package.
    ///
    /// In your final application this information could be stored in
    /// the database instead of package.json.
    /// </summary>
    public sealed class MovieHlsMetadata
    {
        public List<HlsVideoVariant> VideoVariants { get; set; } = [];

        public List<HlsAudioTrack> AudioTracks { get; set; } = [];
    }
}
