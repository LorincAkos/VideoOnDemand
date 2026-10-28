using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Page
{
    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } = [];
        public int TotalCount { get; set; }
    }
}
