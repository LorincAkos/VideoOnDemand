using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs.Movie
{
    public class MovieListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public List<string> Genres { get; set; } = [];
        public int MediaAssetId { get; set; }
        public MediaFileStatus MediaFile{ get; set; }
    }
}
