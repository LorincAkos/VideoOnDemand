using Application.DTOs.Episode;

namespace Application.DTOs.Season
{
    public class SeasonAddDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int SeasonNumber { get; set; }
        public List<EpisodeAddDto> Episodes { get; set; } = [];
    }
}
