using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.MediaAsset
{
    public class MediaAssetDto
    {
        public int Id { get; set; }
        public int? MovieId { get; set; }
        public int? EpisodeId { get; set; }
        public string? OriginalExtension { get; set; }
        public MediaAssetStatus Status { get; set; } = MediaAssetStatus.NoFile;

    }
}
