using Domain.Enums;

namespace Application.DTOs.Transcode
{
    public class TranscodeJobDto
    {
        public int Id { get; set; }
        public TranscodeStatus Status { get; set; }
        public bool IsForced { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
