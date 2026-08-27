using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.Entities
{
    public class EpisodeEntity
    {
        public int Id { get; set; }
        public int SesaonId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int EpisodeNumber { get; set; }
        public string Description {  get; set; } = string.Empty ;
        public int DurationInSecond { get; set; }
        public TranscodeStatus TranscodeStatus { get; set; }

        public SeasonEntity Season { get; set; } = null!;
        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
