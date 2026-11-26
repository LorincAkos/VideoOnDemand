using Domain.Enums;

namespace Application.DTOs.WatchHistory
{
    public class EpisodeWatchStateDto
    {
        public int EpisodeId { get; set; }
        public WatchState? State { get; set; }
    }
}
