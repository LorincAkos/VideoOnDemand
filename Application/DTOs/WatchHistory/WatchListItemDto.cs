using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.WatchHistory
{
    public class WatchListItemDto
    {
        public int Id { get; set; }

        public TitleType Type { get; set; }

        public string Title { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
    }
}
