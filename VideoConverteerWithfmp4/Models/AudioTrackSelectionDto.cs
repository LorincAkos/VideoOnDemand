using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoConverteerWithfmp4.Models
{
    /// <summary>
    /// Final audio information selected by the administrator.
    ///
    /// StreamIndex must NOT be editable by the frontend.
    /// Name, Language and IsDefault can be edited.
    /// </summary>
    public sealed record AudioTrackSelectionDto(
        int StreamIndex,
        string Name,
        string Language,
        bool IsDefault);
}
