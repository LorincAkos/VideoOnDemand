using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.Entities
{
    public class TranscodeJobEntity
    {
        public int Id { get; set; }
        public int MediaAssetId { get; set; }
        public TranscodeStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? LastError { get; set; }

        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
