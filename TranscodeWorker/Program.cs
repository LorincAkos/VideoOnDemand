using Application.Interfaces.Repositories;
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
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

            builder.Services.AddScoped<ITranscodeService, TranscodeService>();
            builder.Services.AddSingleton<FfmpegProcessRunner>();
            builder.Services.AddSingleton<MediaProbeService>();
            builder.Services.AddSingleton<FfmpegService>();
            builder.Services.AddSingleton<HlsPlaylistService>();
            builder.Services.AddSingleton<HlsTranscodingService>();

            builder.Services.AddHostedService<ForcedTranscodeWorker>();
            builder.Services.AddHostedService<ScheduledTranscodeWorker>();


            builder.Services.AddSingleton<TranscodeJobNotifier>();


            var app = builder.Build();

            app.MapPost("/api/transcode/{mediaAssetId:int}/force",
                async (
                    int mediaAssetId,
                    ITranscodeJobRepository repository,
                    TranscodeJobNotifier notifier,
                    CancellationToken ct) =>
                {
                    var jobId = await repository.QueueForcedAsync(
                        mediaAssetId, ct);

                    if (jobId is null)
                        return Results.Conflict();

                    notifier.Notify();

                    return Results.Accepted(value: new { jobId });
                });


            app.Run();
        }
    }
}
