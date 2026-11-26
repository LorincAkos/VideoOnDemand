using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.WatchHistory
{
    public class WatchProgressUpdateDto
    {
        public int? PositionInSeconds { get; set; }
        public bool Ended { get; set; }
    }
}
