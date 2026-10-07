using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Movie
{
    public class MovieAddDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public HighlightType Highlight { get; set; }
        public int DurationInSeconds { get; set; }
        public List<string> GenreNames { get; set; } = [];
    }
}
