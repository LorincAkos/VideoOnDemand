using Domain.Enums;

namespace Application.DTOs.WatchHistory
{
    public class SeriesWatchStateDto
    {
        public WatchState? State { get; set; }
        public int? LastWatchedEpisodeId { get; set; }
        public List<EpisodeWatchStateDto> Episodes { get; set; } = [];
    }
}
