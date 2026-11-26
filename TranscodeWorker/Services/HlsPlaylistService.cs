using Application.Constants;
using System.Text;
using TranscodeWorker.Models;

namespace TranscodeWorker.Services
{
    public class HlsPlaylistService
    {
        private const int AudioBitrateBps = 128_000;
        public static async Task CreateAsync(string outputPath,
        List<VideoRendition> renditions,
        List<HlsAudioTrack> audioTracks, CancellationToken ct)
        {
            string playList = MasterPlaylistBuilder(renditions, audioTracks);

            Directory.CreateDirectory(outputPath);
            string temp = Path.Combine(outputPath, $"master-{Guid.NewGuid():N}.tmp");
            string destination = Path.Combine(outputPath, HlsConstants.MasterPlaylistFileName);
            try
            {
                await File.WriteAllTextAsync(temp, playList, new UTF8Encoding(false), ct);
                File.Move(temp, destination, overwrite: true);
            }
            finally
            {
                if (File.Exists(temp))
                {
                    File.Delete(temp);
                }
            }
        }

        private static string MasterPlaylistBuilder(List<VideoRendition> renditions, List<HlsAudioTrack> audioTracks)
        {
            StringBuilder sb = new();
            sb.AppendLine("#EXTM3U");
            sb.AppendLine("#EXT-X-VERSION:7");
            sb.AppendLine("#EXT-X-INDEPENDENT-SEGMENTS");

            foreach (HlsAudioTrack track in audioTracks)
            {
                sb.AppendLine(
                    "#EXT-X-MEDIA:TYPE=AUDIO,GROUP-ID=\"audio\"," +
                    $"NAME=\"{SanitizeAttributeValue(track.Name)}\"," +
                    $"LANGUAGE=\"{SanitizeAttributeValue(track.Language)}\"," +
                    $"DEFAULT={(track.IsDefault ? "YES" : "NO")},AUTOSELECT=YES," +
                    $"CHANNELS=\"2\",URI=\"{track.PlaylistPath}\"");
            }

            bool hasAudio = audioTracks.Count > 0;
            int audioBandwidth = hasAudio ? AudioBitrateBps : 0;
            string audioAttribute = hasAudio ? ",AUDIO=\"audio\"" : "";
            string codecs = hasAudio ? "avc1.640029,mp4a.40.2" : "avc1.640029";

            foreach (VideoRendition rendition in renditions)
            {
                int bandwidth = rendition.MaxRateKbps * 1000 + audioBandwidth;
                int averageBandwidth = rendition.BitrateKbps * 1000 + audioBandwidth;

                sb.AppendLine(
                    $"#EXT-X-STREAM-INF:BANDWIDTH={bandwidth}," +
                    $"AVERAGE-BANDWIDTH={averageBandwidth}," +
                    $"RESOLUTION={rendition.Width}x{rendition.Height}," +
                    $"CODECS=\"{codecs}\"{audioAttribute}");

                sb.AppendLine($"video/{rendition.Name}/{HlsConstants.VariantPlaylistFileName}");
            }

            return sb.ToString();
        }

        private static string SanitizeAttributeValue(string value)
        {
            return value
                .Replace('"', '\'')
                .Replace("\r\n", " ")
                .Replace('\r', ' ')
                .Replace('\n', ' ');
        }
    }
}
