using System.ComponentModel.DataAnnotations;

namespace TranscodeWorker.Options
{
    public class TranscodeOptions
    {
        public const string SectionName = "Transcode";

        [Range(1, int.MaxValue)]
        public int MaxParallelForcedJobs { get; set; }

        [Range(1, int.MaxValue)]
        public int RecoveryIntervalSeconds { get; set; }

        [Range(1, int.MaxValue)]
        public int ScheduledIntervalHours { get; set; }
    }
}
