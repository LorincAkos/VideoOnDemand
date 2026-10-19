using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.Entities
{
    public class UploadSessionEntity
    {
        public int Id { get; set; }
        public int MediaAssetId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public int ChunkSize { get; set; }
        public int TotalChunks { get; set; }
        public UploadStatus Status { get; set; } = UploadStatus.Uploading;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<UploadedChunkEntity> Chunks { get; set; } = []; 
        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
