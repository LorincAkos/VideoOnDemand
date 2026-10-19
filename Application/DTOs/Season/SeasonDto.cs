using Application.DTOs.Episode;

namespace Application.DTOs.Season
{
    public class SeasonDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int SeasonNumber { get; set; }
        public List<EpisodeDto> Episodes { get; set; } = [];
    }
}
