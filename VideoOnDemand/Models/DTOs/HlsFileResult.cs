namespace VideoOnDemand.Models.DTOs
{
    public class HlsFileResult
    {
        public bool Success { get; set; }
        public string? FullPath { get; set; }
        public string? ContentType { get; set; }
        public string? Error { get; set; }
    }
}
