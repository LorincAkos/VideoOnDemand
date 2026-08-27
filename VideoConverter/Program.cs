using System.Diagnostics;
using System.Text;
using VideoOnDemand.Repositories;
using VideoOnDemand.Context;

namespace VideoConverter
{
    internal class Program
    {

        private static readonly string InputFile = @"C:\Users\Desktop\Downloads\AnimeRaptors_Radiant_-_20._resz_720p.720.mp4";
        private static readonly string OutputDir = @"E:\Clips\Final\HLS\2";

        private static readonly string FfmpegExe = "ffmpeg";

        static async Task<int> Main()
        {
            try
            {
                if (!File.Exists(InputFile))
                {
                    Console.Error.WriteLine($"Input file not found: {InputFile}");
                    return 1;
                }

                Directory.CreateDirectory(OutputDir);

                string playlistPath = Path.Combine(OutputDir, "index.m3u8");
                string segmentTemplate = Path.Combine(OutputDir, "seg_%03d.ts");

                string args =
                    $"-y -i \"{InputFile}\" " +
                    "-filter_complex \"[0:v]split=3[v1][v2][v3];" +
                    "[v1]scale=1920:1080[v1out];" +
                    "[v2]scale=1280:720[v2out];" +
                    "[v3]scale=854:480[v3out]\" " +
                    "-map [v1out] -map 0:a " +
                    "-map [v2out] -map 0:a " +
                    "-map [v3out] -map 0:a " +
                    "-c:v libx264 -preset veryfast -crf 20 -g 60 -sc_threshold 0 " +
                    "-c:a aac -b:a 128k " +
                    "-var_stream_map \"v:0,a:0 v:1,a:1 v:2,a:2\" " +
                    "-master_pl_name master.m3u8 " +
                    "-f hls -hls_time 6 -hls_playlist_type vod " +
                    $"-hls_segment_filename \"{OutputDir}/v%v/seg_%03d.ts\" " +
                    $"{OutputDir}/v%v/index.m3u8";

                Console.WriteLine("Running ffmpeg...");
                Console.WriteLine($"{FfmpegExe} {args}");
                Console.WriteLine();

                int exitCode = await RunProcessAsync(FfmpegExe, args);

                if (exitCode == 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("✅ HLS conversion complete.");
                    Console.WriteLine($"Playlist: {playlistPath}");
                    return 0;
                }

                Console.Error.WriteLine();
                Console.Error.WriteLine($"❌ ffmpeg exited with code {exitCode}");
                return exitCode;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Unhandled error:");
                Console.Error.WriteLine(ex);
                return 1;
            }
        }

        private static Task<int> RunProcessAsync(string fileName, string arguments)
        {
            TaskCompletionSource<int> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

            ProcessStartInfo psi = new()
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            Process p = new() { StartInfo = psi, EnableRaisingEvents = true };

            p.OutputDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    Console.WriteLine(e.Data);
            };

            p.ErrorDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    Console.Error.WriteLine(e.Data);
            };

            p.Exited += (_, __) =>
            {
                tcs.TrySetResult(p.ExitCode);
                p.Dispose();
            };

            if (!p.Start())
                throw new InvalidOperationException("Failed to start ffmpeg process.");

            p.BeginOutputReadLine();
            p.BeginErrorReadLine();

            return tcs.Task;
        }
    }
}

