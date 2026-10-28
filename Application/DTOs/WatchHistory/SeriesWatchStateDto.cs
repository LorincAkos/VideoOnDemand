using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.WatchHistory
{
    public class SeriesWatchStateDto
    {
        public WatchState? State { get; set; }
        public int? LastWatchedEpisodeId { get; set; }
        public List<EpisodeWatchStateDto> Episodes { get; set; } = [];
    }
}
