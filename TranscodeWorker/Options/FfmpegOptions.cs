using System.ComponentModel.DataAnnotations;

namespace TranscodeWorker.Options
{
    public class FfmpegOptions
    {
        public const string SectionName = "Ffmpeg";

        [Required]
        public string Executable { get; set; } = string.Empty;

        [Required]
        public string ProbeExecutable { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SegmentDurationInSeconds { get; set; }
    }
}
