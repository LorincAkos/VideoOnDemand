using System.Globalization;
using System.Text.Json;
using TranscodeWorker.Models;
using TranscodeWorker.Options;

namespace TranscodeWorker.Services
{
    public class MediaProbeService
    {
        public static async Task<MediaMetadata> ProbeAsync(string inputPath, FfmpegOptions settings, CancellationToken ct)
        {
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Input media file not found.", inputPath);

            string json = await FfmpegProcessRunner.RunAsync(
                settings.ProbeExecutable,
                [
                    "-v",
                    "error",
                    "-show_entries",
                    "format=duration:stream=index,codec_type,width,height:stream_tags=language,title",
                    "-of",
                    "json",
                    inputPath
                ],
                workingDirectory: null,
                ct);

            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            JsonElement streams = root.GetProperty("streams");

            VideoSource? video = null;
            List<AudioSource> audioTracks = [];

            foreach (JsonElement stream in streams.EnumerateArray())
            {
                string type = stream.GetProperty("codec_type").GetString() ?? "";
                int index = stream.GetProperty("index").GetInt32();

                if (type == "video" && video is null
                    && stream.TryGetProperty("width", out JsonElement width)
                    && stream.TryGetProperty("height", out JsonElement height))
                {
                    video = new VideoSource(index, width.GetInt32(), height.GetInt32());
                }
                else if (type == "audio")
                {
                    audioTracks.Add(ReadAudioSource(stream, index, audioTracks.Count + 1));
                }
            }

            return new MediaMetadata(video, audioTracks, ReadDuration(root));
        }

        private static AudioSource ReadAudioSource(
        JsonElement stream,
        int streamIndex,
        int trackNumber)
        {
            string language = "und";
            string name = $"Audio-{trackNumber}";

            if (stream.TryGetProperty("tags", out JsonElement tags))
            {
                foreach (JsonProperty tag in tags.EnumerateObject())
                {
                    if (tag.Name.Equals("language", StringComparison.OrdinalIgnoreCase))
                    {
                        language = tag.Value.GetString() ?? language;
                    }
                    else if (tag.Name.Equals("title", StringComparison.OrdinalIgnoreCase))
                    {
                        name = tag.Value.GetString() ?? name;
                    }
                }
            }

            return new AudioSource(streamIndex, language, name);
        }

        private static double ReadDuration(JsonElement root)
        {
            if (root.TryGetProperty("format", out JsonElement format)
                && format.TryGetProperty("duration", out JsonElement durationElement)
                && double.TryParse(durationElement.GetString(), CultureInfo.InvariantCulture, out double duration))
            {
                return duration;
            }

            return 0d;
        }
    }
}
