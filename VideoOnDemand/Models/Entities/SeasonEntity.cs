namespace VideoOnDemand.Models.Entities
{
    public class SeasonEntity
    {
        public int Id { get; set; }
        public int SeriesId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty ;
        public int SeasonNumber { get; set; }

        public SeriesEntity Series { get; set; } = null!;
        public List<EpisodeEntity> Episodes { get; set; } = [];

    }
}
