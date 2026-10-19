namespace VideoOnDemand.Models.DTOs.Upload
{
    public class CreateUploadDto
    {
        public string FileName { get; set; } = string.Empty;
        public int MediaAssetId { get; set; }
        public long FileSize { get; set; }
        public int ChunkSize { get; set; }
        public int TotalChunks { get; set; }
    }
}
