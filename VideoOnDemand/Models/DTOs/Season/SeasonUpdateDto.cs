namespace VideoOnDemand.Models.DTOs.Season
{
    public class SeasonUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int SeasonNumber { get; set; }
    }
}
