using Application.DTOs.Page;
using Domain.Enums;

namespace Application.DTOs.WatchHistory
{
    public class WatchListSearchDto : PageRequestDto
    {
        public WatchState State { get; set; }
    }
}
