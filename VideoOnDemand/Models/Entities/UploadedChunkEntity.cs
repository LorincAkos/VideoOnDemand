namespace VideoOnDemand.Models.Entities
{
    public class UploadedChunkEntity
    {
        public int Id { get; set; }

        public int UploadSessionId { get; set; }

        public int ChunkIndex { get; set; }

        public long Size { get; set; }

        public string Sha256 { get; set; } = string.Empty;

        public UploadSessionEntity UploadSession { get; set; } = null!;
    }
}
