using Domain.Enums;

namespace Domain.Entities
{
    public class MediaAssetEntity
    {
        public int Id { get; set; }
        public int? MovieId { get; set; }
        public int? EpisodeId { get; set; }
        public string OriginalExtension { get; set; } = string.Empty;
        public bool IsDeleting { get; set; } = false;
        public MediaAssetStatus Status { get; set; } = MediaAssetStatus.NoFile;

        public MovieEntity? Movie { get; set; }
        public EpisodeEntity? Episode { get; set; }
        public List<TranscodeJobEntity> TranscodeJobs { get; set; } = [];
        public List<UploadSessionEntity> UploadSessions { get; set; } = [];
        public List<WatchProgressEntity> WatchProgress { get; set; } = [];
    }
}
