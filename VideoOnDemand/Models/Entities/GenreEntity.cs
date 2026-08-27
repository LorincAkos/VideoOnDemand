namespace VideoOnDemand.Models.Entities
{
    public class GenreEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<TitleEntity> Titles { get; set; } = [];
    }
}
