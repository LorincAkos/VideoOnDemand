using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace TranscodeWorker.Services
{
    public class FfmpegProcessRunner
    {
        public async Task<string> RunAsync(
            string executable,
            IEnumerable<string> arguments,
            string? workingDirectory,
            CancellationToken ct)
        {
            using Process process = new()
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = executable,
                    WorkingDirectory = workingDirectory ?? Environment.CurrentDirectory,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                }
            };

            foreach (string argument in arguments)
                process.StartInfo.ArgumentList.Add(argument);

            process.Start();

            Task<string> outputTask = process.StandardOutput.ReadToEndAsync(ct);

            Task<string> errorTask = process.StandardError.ReadToEndAsync(ct);

            try
            {
                await process.WaitForExitAsync(ct);
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
                await process.WaitForExitAsync(CancellationToken.None);
                throw;
            }
            string output = await outputTask;
            string error = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"{executable} failed: {error}");
            }

            return output;
        }
    }
}
