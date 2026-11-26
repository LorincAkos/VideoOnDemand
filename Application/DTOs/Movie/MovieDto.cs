using Domain.Enums;

namespace Application.DTOs.Movie
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public HighlightType Highlight { get; set; }
        public List<string> Genres { get; set; } = [];
        public int? DurationInSeconds { get; set; }
        public int MediaAssetId { get; set; }
        public MediaAssetStatus MediaAssetStatus { get; set; }
    }
}
