using System;
using System.Collections.Generic;
using System.Text;
using TranscodeWorker.Models;

namespace TranscodeWorker.Services
{
    public class HlsPlaylistService
    {
        public async Task CreateAsync(string outputPath,
        IReadOnlyList<VideoRendition> renditions,
        IReadOnlyList<HlsAudioTrack> audioTracks, CancellationToken ct)
        {
            var text = new StringBuilder();
            text.AppendLine("#EXTM3U");
            text.AppendLine("#EXT-X-VERSION:7");
            text.AppendLine("#EXT-X-INDEPENDENT-SEGMENTS");

            foreach (var track in audioTracks)
            {
                text.AppendLine(
                    "#EXT-X-MEDIA:TYPE=AUDIO,GROUP-ID=\"audio\"," +
                    $"NAME=\"{Escape(track.Name)}\"," +
                    $"LANGUAGE=\"{Escape(track.Language)}\"," +
                    $"DEFAULT={(track.IsDefault ? "YES" : "NO")},AUTOSELECT=YES," +
                    $"CHANNELS=\"2\",URI=\"{track.PlaylistPath}\"");
            }

            foreach (var rendition in renditions)
            {
                int bandwidth = rendition.MaxRateKbps * 1000 + (audioTracks.Count > 0 ? 128_000 : 0);
                int average = rendition.BitrateKbps * 1000 + (audioTracks.Count > 0 ? 128_000 : 0);
                string audio = audioTracks.Count > 0 ? ",AUDIO=\"audio\"" : "";
                string codecs = audioTracks.Count > 0 ? "avc1.640029,mp4a.40.2" : "avc1.640029";
                text.AppendLine($"#EXT-X-STREAM-INF:BANDWIDTH={bandwidth}," +
                    $"AVERAGE-BANDWIDTH={average}," +
                    $"RESOLUTION={rendition.Width}x{rendition.Height}," +
                    $"CODECS=\"{codecs}\"{audio}");
                text.AppendLine($"video/{rendition.Name}/index.m3u8");
            }

            Directory.CreateDirectory(outputPath);
            string temp = Path.Combine(outputPath, $"master-{Guid.NewGuid():N}.tmp");
            string destination = Path.Combine(outputPath, "master.m3u8");
            try
            {
                await File.WriteAllTextAsync(temp, text.ToString(), new UTF8Encoding(false), ct);
                File.Move(temp, destination, overwrite: true);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        private static string Escape(string value) =>
            value.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
