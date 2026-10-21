using Application.Enums;
using Domain.Enums;

namespace Application.DTOs.MediaAsset
{
    public class TranscodeQueueDto
    {
        public int MediaAssetId { get; set; }
        public TitleType Type { get; set; }
        public int? JobId { get; set; }
        public bool IsForced { get; set; }
        public TranscodeQueueStatus Status { get; set; }
    }
}
