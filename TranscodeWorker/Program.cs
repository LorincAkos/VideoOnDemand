using Application;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Infrastructure;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Storage;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using TranscodeWorker.Options;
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

            //builder.Services.AddApplication();
            builder.Services.AddDatabase(builder.Configuration, builder.Environment);


            builder.Services.AddScoped<IMediaAssetRepository, MediaAssetRepository>();
            builder.Services.AddScoped<ITranscodeJobRepository, TranscodeJobRepository>();
            builder.Services.AddScoped<ITranscodeService, TranscodeService>();
            builder.Services.AddScoped<IVideoPathService, VideoPathService>();
            builder.Services.AddScoped<IMediaFileService, MediaFileService>();
            //builder.Services.AddScoped<IMediaAssetService, MediaAssetService>();
            builder.Services.AddScoped<ITranscodeJobService, TranscodeJobService>();
            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<IEpisodeRepository, EpisodeRepository>();
            //builder.Services.AddScoped<IUploadRepository, UploadRepository>();

            builder.Services.AddScoped<HlsTranscodingService>();
            builder.Services.AddSingleton<FfmpegProcessRunner>();
            builder.Services.AddSingleton<MediaProbeService>();
            builder.Services.AddSingleton<FfmpegService>();
            builder.Services.AddSingleton<HlsPlaylistService>();

            builder.Services.AddHostedService<ForcedTranscodeWorker>();
            builder.Services.AddHostedService<ScheduledTranscodeWorker>();

            builder.Services.AddSingleton<TranscodeJobNotifier>();

            builder.Services.AddOptions<FfmpegOptions>()
                .BindConfiguration(FfmpegOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services.AddOptions<TranscodeOptions>()
                .BindConfiguration(TranscodeOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            var app = builder.Build();

            app.MapPost(
                "/api/transcode/{mediaAssetId:int}/force",
                QueueForcedTranscodeAsync);

            await RecoverInterruptedJobsAsync(app);

            await app.RunAsync();
        }

        private static async Task RecoverInterruptedJobsAsync(WebApplication app)
        {
            await using AsyncServiceScope scope = app.Services.CreateAsyncScope();

            ITranscodeJobService transcodeJobService = scope.ServiceProvider
                .GetRequiredService<ITranscodeJobService>();

            int recovered = await transcodeJobService.RecoverInterruptedJobsAsync(
                app.Lifetime.ApplicationStopping);

            app.Logger.LogInformation(
                "Recovered {Count} interrupted transcode jobs.", recovered);
        }

        private static async Task<IResult> QueueForcedTranscodeAsync(
            int mediaAssetId,
            ITranscodeJobService transcodeJobService,
            TranscodeJobNotifier notifier,
            CancellationToken ct)
        {
            int? jobId = await transcodeJobService.QueueForcedAsync(mediaAssetId, ct);

            if (jobId is null)
            {
                return Results.Conflict();
            }

            notifier.Notify();

            return Results.Accepted(value: jobId.Value);
        }
    }
}
