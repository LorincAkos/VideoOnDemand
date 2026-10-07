using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Movie
{
    public class MovieSearchDto
    {
        public HighlightType Highlight { get; set; }
        public List<string> Genres { get; set; } = [];
    }
}
