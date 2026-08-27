using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.Entities
{
    public class MediaAssetEntity
    {
        public int Id { get; set; }
        public int? MovieId { get; set; }
        public int? EpisodeId { get; set; }
        public string RawPath { get; set; } = string.Empty;
        public string HlsPath { get; set; } = string.Empty;
        public MediaAssetStatus Status { get; set; }

        public MovieEntity? Movie { get; set; }
        public EpisodeEntity? Episode { get; set; }
        public TranscodeJobEntity TranscodeJob { get; set; } = null!;
    }
}
