namespace VideoOnDemand.Models.DTOs.Episode
{
    public class EpisodeDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int EpisodeNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public int DurationInSeconds { get; set; }
    }
}
