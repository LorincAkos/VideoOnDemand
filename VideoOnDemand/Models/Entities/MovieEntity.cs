using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.Entities
{
    public class MovieEntity
    {
        public int Id { get; set; }
        public int TitleId { get; set; }
        public int DurationInSeconds { get; set; }

        public TitleEntity TitleEntity { get; set; } = null!;
        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
