using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs
{
    public class MovieSearchDto
    {
        public HighlightType Highlight { get; set; }
        public List<string> Genres { get; set; } = [];
    }
}
