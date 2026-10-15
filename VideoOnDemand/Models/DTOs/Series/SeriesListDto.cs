using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Series
{
    public class SeriesListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public List<string> Genres { get; set; } = [];
        public MediaFileStatus MediaFile { get; set; }
    }
}
