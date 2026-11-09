using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
       this IServiceCollection services,
       IConfiguration configuration,
       IHostEnvironment environment)
        {
            // Database
            string relativeDbPath = configuration["Database:Path"]
                ?? throw new InvalidOperationException(
                    "Database path is not configured.");

            string dbPath = Path.GetFullPath(
                Path.Combine(
                    environment.ContentRootPath,
                    relativeDbPath));

            Directory.CreateDirectory(
                Path.GetDirectoryName(dbPath)!);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // Repositories
            services.AddScoped<IMovieRepository, MovieRepository>();
            services.AddScoped<ISeriesRepository, SeriesRepository>();
            services.AddScoped<ISeasonRepository, SeasonRepository>();
            services.AddScoped<IEpisodeRepository, EpisodeRepository>();
            services.AddScoped<IGenreRepository, GenreRepository>();
            services.AddScoped<IMediaAssetRepository, MediaAssetRepository>();
            services.AddScoped<IUploadRepository, UploadRepository>();
            services.AddScoped<ITranscodeJobRepository, TranscodeJobRepository>();
            services.AddScoped<IWatchHistoryRepository, WatchHistoryRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();

            // Storage
            services.AddScoped<IVideoPathService, VideoPathService>();
            services.AddScoped<IMediaFileService, MediaFileService>();

            return services;
        }
    }
}
