using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Series
{
    public class SeriesCatalogDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly Release { get; set; }
        public int NumberOfSeasons { get; set; }
        public TitleType Type { get; set; }
        public HighlightType Highlight {  get; set; }
        public List<string> Genres { get; set; } = [];
    }
}
