using Application.DTOs.Page;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.WatchHistory
{
    public class WatchListSearchDto : PageRequestDto
    {
        [Required]
        [EnumDataType(typeof(WatchState))]
        public WatchState? State { get; set; }
    }
}
