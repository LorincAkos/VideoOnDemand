using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Page
{
    public class PageRequestDto
    {
        [Range(0, 1_000_000)]
        public int PageIndex { get; set; }

        [Range(1, 100)]
        public int PageSize { get; set; } = 5;
    }
}
