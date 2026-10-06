using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VideoConverteerWithfmp4.Models
{
    /// <summary>
    /// Raw JSON structure returned by ffprobe.
    /// </summary>
    internal class FfProbeResult
    {
        [JsonPropertyName("streams")]
        public List<FfProbeStream> Streams { get; set; } = [];

        [JsonPropertyName("format")]
        public FfProbeFormat? Format { get; set; }
    }
}
