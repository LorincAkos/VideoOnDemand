using Application;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using TranscodeWorker.Services;
using TranscodeWorker.Services.Interfaces;
using TranscodeWorker.Workers;

namespace TranscodeWorker
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

            builder.Services.AddScoped<ITranscodeService, TranscodeService>();
            builder.Services.AddScoped<HlsTranscodingService>();
            builder.Services.AddSingleton<FfmpegProcessRunner>();
            builder.Services.AddSingleton<MediaProbeService>();
            builder.Services.AddSingleton<FfmpegService>();
            builder.Services.AddSingleton<HlsPlaylistService>();

            builder.Services.AddHostedService<ForcedTranscodeWorker>();
            builder.Services.AddHostedService<ScheduledTranscodeWorker>();

            builder.Services.AddSingleton<TranscodeJobNotifier>();


            var app = builder.Build();

            await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
            {
                ITranscodeJobService transcodeJobService = scope.ServiceProvider.GetRequiredService<ITranscodeJobService>();

                int recovered = await transcodeJobService.RecoverInterruptedJobsAsync(app.Lifetime.ApplicationStopping);

                app.Logger.LogInformation("Recovered {Count} interrupted transcode jobs.", recovered);
            }

            app.MapPost("/api/transcode/{mediaAssetId:int}/force",
                async (
                    int mediaAssetId,
                    ITranscodeJobService transcodeJobService,
                    TranscodeJobNotifier notifier,
                    CancellationToken ct) =>
                {
                    int? jobId = await transcodeJobService.QueueForcedAsync(mediaAssetId, ct);

                    if (jobId is null)
                        return Results.Conflict();

                    notifier.Notify();

                    return Results.Accepted(value: jobId);
                });

            await app.RunAsync();
        }
    }
}
