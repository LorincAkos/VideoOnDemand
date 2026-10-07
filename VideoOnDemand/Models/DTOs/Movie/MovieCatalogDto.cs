using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Movie
{
    public class MovieCatalogDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly Release { get; set; }
        public int DurationInSeconds { get; set; }
        public TitleType Type { get; set; }
        public List<string> Genres { get; set; } = [];
    }
}
