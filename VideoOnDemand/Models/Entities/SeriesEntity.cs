namespace VideoOnDemand.Models.Entities
{
    public class SeriesEntity
    {
        public int Id { get; set; }
        public int TitleId { get; set; }
        public int NumberOfSeasons { get; set; }

        public TitleEntity TitleEntity { get; set; } = null!;
        public List<SeasonEntity> Seasons { get; set; } = [];
    }
}
