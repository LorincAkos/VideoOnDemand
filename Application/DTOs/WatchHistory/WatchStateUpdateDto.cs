using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.WatchHistory
{
    public class WatchStateUpdateDto
    {
        [Required]
        [EnumDataType(typeof(WatchState))]
        public WatchState? State { get; set; }
    }
}
