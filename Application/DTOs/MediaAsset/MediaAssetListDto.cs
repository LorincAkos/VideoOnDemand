using Domain.Enums;

namespace Application.DTOs.MediaAsset
{
    public class MediaAssetListDto
    {
        public int Id { get; set; }
        public TitleType Type { get; set; }
        public MediaAssetStatus Status { get; set; }
        public int LogCount { get; set; }
    }
}
