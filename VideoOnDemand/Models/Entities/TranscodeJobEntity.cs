using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.Entities
{
    public class TranscodeJobEntity
    {
        public int Id { get; set; }
        public int MediaAssetId { get; set; }
        public TranscodeStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CompletedAt { get; set; }
        public string LastError { get; set; } = string.Empty;

        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
