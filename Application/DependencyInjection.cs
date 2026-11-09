using Application.Interfaces.Services;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
        this IServiceCollection services)
        {
            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<ISeriesService, SeriesService>();
            services.AddScoped<ISeasonService, SeasonService>();
            services.AddScoped<IEpisodeService, EpisodeService>();
            services.AddScoped<IGenreService, GenreService>();
            services.AddScoped<IMediaAssetService, MediaAssetService>();
            services.AddScoped<ITranscodeJobService, TranscodeJobService>();
            services.AddScoped<IWatchHistoryService, WatchHistoryServcie>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();

            return services;
        }
    }
}
