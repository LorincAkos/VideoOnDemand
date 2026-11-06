using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using TranscodeWorker.Models;

namespace TranscodeWorker.Services
{
    public class MediaProbeService(FfmpegProcessRunner runner)
    {
        public async Task<MediaMetadata> ProbeAsync(string inputPath, CancellationToken ct)
        {
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Input media file not found.", inputPath);

            string json = await runner.RunAsync("ffprobe",
            [
                "-v", "error", "-show_entries",
            "format=duration:stream=index,codec_type,width,height:stream_tags=language,title",
            "-of", "json", inputPath
            ], null, ct);

            VideoSource? video = null;
            List<AudioSource> audio = [];
            double duration = 0;

            using var document = JsonDocument.Parse(json);
            JsonElement streams = document.RootElement.GetProperty("streams");

            foreach (JsonElement stream in streams.EnumerateArray())
            {
                string type = stream.GetProperty("codec_type").GetString() ?? "";
                int index = stream.GetProperty("index").GetInt32();

                if (type == "video" && video is null &&
                    stream.TryGetProperty("width", out JsonElement width) &&
                    stream.TryGetProperty("height", out JsonElement height))
                {
                    video = new VideoSource(index, width.GetInt32(), height.GetInt32());
                }
                else if (type == "audio")
                {
                    string language = "und";
                    string name = $"Audio {audio.Count + 1}";
                    if (stream.TryGetProperty("tags", out JsonElement tags))
                    {
                        foreach (var tag in tags.EnumerateObject())
                        {
                            if (tag.Name.Equals("language", StringComparison.OrdinalIgnoreCase))
                                language = tag.Value.GetString() ?? "und";
                            if (tag.Name.Equals("title", StringComparison.OrdinalIgnoreCase))
                                name = tag.Value.GetString() ?? name;
                        }
                    }
                    audio.Add(new AudioSource(index, language, name));
                }
            }

            if (document.RootElement.TryGetProperty("format", out JsonElement format) &&
                format.TryGetProperty("duration", out JsonElement durationElement))
            {
                double.TryParse(
                    durationElement.GetString(),
                    CultureInfo.InvariantCulture,
                    out duration);
            }
            return new MediaMetadata(video, audio, duration);
        }
    }
}
