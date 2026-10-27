using Domain.Enums;

namespace Application.DTOs.MediaAsset
{
    public class MediaAssetListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public TitleType Type { get; set; }
        public MediaAssetStatus Status { get; set; }
        public int LogCount { get; set; }
    }
}
