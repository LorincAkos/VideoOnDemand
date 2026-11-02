namespace Domain.Entities
{
    public class MovieEntity
    {
        public int Id { get; set; }
        public int TitleId { get; set; }
        public int? DurationInSeconds { get; set; } = null;

        public TitleEntity TitleEntity { get; set; } = null!;
        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
