namespace Domain.Entities
{
    public class EpisodeEntity
    {
        public int Id { get; set; }
        public int SeasonId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int EpisodeNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? DurationInSeconds { get; set; } = null;

        public SeasonEntity Season { get; set; } = null!;
        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
