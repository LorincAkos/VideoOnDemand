using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.WatchHistory
{
    public class EpisodeWatchStateDto
    {
        public int EpisodeId { get; set; }

        public WatchState? State { get; set; }
    }
}
