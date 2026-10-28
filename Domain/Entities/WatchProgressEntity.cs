using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class WatchProgressEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MediaAssetId { get; set; }
        public int PositionInSeconds { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime LastWatchedAt { get; set; }

        public UserEntity User { get; set; } = null!;
        public MediaAssetEntity MediaAsset { get; set; } = null!;
    }
}
