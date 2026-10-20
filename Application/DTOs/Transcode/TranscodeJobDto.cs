using Domain.Enums;

namespace Application.DTOs.Transcode
{
    public class TranscodeJobDto
    {
        public int Id;
        public int MediaAssetId;
        public TranscodeStatus Status;
        public bool IsForced;
        public DateTime CreatedAt;
        public DateTime? StartedAt;
        public DateTime? CompletedAt;
        public string? ErrorMessage;
    }
}
