using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Series
{
    public class SeriesAddDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public HighlightType Highlight { get; set; }
        public List<string> GenreNames { get; set; } = [];
        public List<SeasonAddDto> Seasons { get; set; } = [];
    }
}
