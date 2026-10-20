using Domain.Enums;

namespace Domain.Entities
{
    public class TranscodeJobEntity
    {
        public int Id { get; set; }
        public int MediaAssetId { get; set; }
        public TranscodeStatus Status { get; set; }
        public bool IsForced { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? ErrorMessage { get; set; }

        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
