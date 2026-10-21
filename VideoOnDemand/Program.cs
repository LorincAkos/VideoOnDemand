
using Application;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using VideoOnDemand.Clients;
using VideoOnDemand.Repositories;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularDev", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
                options.AddPolicy("AllowAngularDevTwo", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:59651")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddHttpClient<TranscodeWorkerClient>(client =>
            {
                client.BaseAddress = new Uri(
                    builder.Configuration["TranscodeWorker:BaseUrl"]
                    ?? throw new InvalidOperationException(
                        "Transcode Worker URL is not configured."));
            });

            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);


            builder.Services.AddScoped<IVideoRepository, VideoRepository>();
            builder.Services.AddScoped<IVideoService, VideoService>();
            builder.Services.AddScoped<IUploadService, UploadService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

                using var scope = app.Services.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();


                await DataSeeder.SeedAsync(context);
            }

            //app.UseHttpsRedirection();

            app.UseCors("AllowAngularDev");
            app.UseCors("AllowAngularDevTwo");

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
