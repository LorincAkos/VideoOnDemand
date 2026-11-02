using Domain.Enums;

namespace Application.DTOs.Episode
{
    public class EpisodeDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int EpisodeNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? DurationInSeconds { get; set; }

        public int MediaAssetId { get; set; }
        public MediaAssetStatus MediaAssetStatus { get; set; }
    }
}
