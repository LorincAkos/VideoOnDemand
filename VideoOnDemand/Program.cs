
using System;
using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Repositories;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;
using Lib.Services;

namespace VideoOnDemand
{
    public class Program
    {
        public static void Main(string[] args)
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

            //Create the .db file and folder if doesn't exist
            Directory.CreateDirectory("Database");
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<IVideoRepository, VideoRepository>();
            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<ISeriesRepository, SeriesRepository>();
            builder.Services.AddScoped<ISeasonRepository, SeasonRepository>();
            builder.Services.AddScoped<IEpisodeRepository, EpisodeRepository>();
            builder.Services.AddScoped<IGenreRepository, GenreRepository>();
            builder.Services.AddScoped<IUploadRepository, UploadRepository>();
            builder.Services.AddScoped<IMediaAssetRepository, MediaAssetRepository>();

            builder.Services.AddScoped<IVideoService, VideoService>();
            builder.Services.AddScoped<IMovieService,MovieService>();
            builder.Services.AddScoped<ISeriesService,SeriesService>();
            builder.Services.AddScoped<ISeasonService,SeasonService>();
            builder.Services.AddScoped<IEpisodeService,EpisodeService>();
            builder.Services.AddScoped<IGenreService, GenreService>();
            builder.Services.AddScoped<IUploadService, UploadService>();

            builder.Services.AddSingleton<VideoPathService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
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
