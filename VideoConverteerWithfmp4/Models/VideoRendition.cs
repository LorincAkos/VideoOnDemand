using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoConverteerWithfmp4.Models
{
    /// <summary>
    /// Describes one adaptive bitrate video rendition.
    /// </summary>
    public sealed record VideoRendition(
        string Name,
        int Width,
        int Height,
        int BitrateKbps,
        int MaxRateKbps,
        int BufferSizeKbps);
}
