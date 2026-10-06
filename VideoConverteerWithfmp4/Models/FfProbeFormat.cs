using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VideoConverteerWithfmp4.Models
{
    internal class FfProbeFormat
    {
        [JsonPropertyName("duration")]
        public string? Duration { get; set; }
    }
}
