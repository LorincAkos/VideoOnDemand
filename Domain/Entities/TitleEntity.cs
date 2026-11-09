using Domain.Enums;

namespace Domain.Entities
{
    public class TitleEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly ReleaseDate {  get; set; }
        public TitleType Type { get; set; }
        public HighlightType Highlight {  get; set; }

        public MovieEntity? Movie { get; set; }
        public SeriesEntity? Series { get; set; }
        public List<GenreEntity> Genres { get; set; } = [];
        public List<WatchStateEntity> WatchState { get; set; } = [];

    }
}
