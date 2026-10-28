using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.WatchHistory
{
    public class WatchProgressUpdateDto
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int? PositionInSeconds { get; set; }

        public bool Ended { get; set; }
    }
}
