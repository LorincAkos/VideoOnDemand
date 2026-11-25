using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models.QueryResults
{
    public sealed record SaveProgressResult(int TitleId, int? DurationInSeconds, bool IsMovie);
}
