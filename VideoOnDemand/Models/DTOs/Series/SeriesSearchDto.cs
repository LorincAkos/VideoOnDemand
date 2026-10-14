using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Series
{
    public class SeriesSearchDto
    {
        public HighlightType Highlight { get; set; } = HighlightType.All;
        public string[]? Genres { get; set; } = null;
    }
}
