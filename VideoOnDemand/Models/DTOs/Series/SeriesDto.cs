using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Series
{
    public class SeriesDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly ReleaseDate {  get; set; } 
        public HighlightType Highlight {  get; set; }
        public List<string> Genres { get; set; } = [];
        public List<SeasonDto> Seasons { get; set; } = [];
    }
}
