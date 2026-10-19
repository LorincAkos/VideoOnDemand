using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using TranscodeWorker.Services;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddHttpClient("VideoApi", client =>
            {
                client.BaseAddress = new Uri(
                    builder.Configuration["VideoApi:BaseUrl"]!);
            });

            builder.Services.AddSingleton<TranscodeExecutionTracker>();

            //builder.Services.AddScoped<ITranscodeService, TranscodeService>();

            builder.Services.AddSingleton<ForcedTranscodeRunner>();

            builder.Services.AddHostedService(
                sp => sp.GetRequiredService<ForcedTranscodeRunner>());

            builder.Services.AddHostedService<Worker>();

            var app = builder.Build();

            app.MapPost("/api/transcode/{id:int}",
                (int id, ForcedTranscodeRunner runner) =>
                {
                    if (!runner.Start(id))
                        return Results.Conflict(
                            "This media asset is already being transcoded.");

                    return Results.Accepted();
                });

            app.Run();
        }
    }
}
