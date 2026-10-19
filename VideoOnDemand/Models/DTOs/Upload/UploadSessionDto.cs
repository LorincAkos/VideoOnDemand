namespace VideoOnDemand.Models.DTOs.Upload
{
    public class UploadSessionDto
    {
        public int UploadId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public int ChunkSize { get; set; }

        public int TotalChunks { get; set; }

        public List<int> UploadedChunks { get; set; } = [];

        public string Status { get; set; } = string.Empty;
    }
}
