
using Application;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Domain.Entities;
using Infrastructure;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.RateLimiting;
using VideoOnDemand.Authentication;
using VideoOnDemand.Clients;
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
                options.AddPolicy("Angular", policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:4200",
                            "https://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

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

            //builder.Services.AddApplication();
            builder.Services.AddDatabase(builder.Configuration, builder.Environment);

            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<ISeriesRepository, SeriesRepository>();
            builder.Services.AddScoped<ISeasonRepository, SeasonRepository>();
            builder.Services.AddScoped<IEpisodeRepository, EpisodeRepository>();
            builder.Services.AddScoped<IGenreRepository, GenreRepository>();
            builder.Services.AddScoped<IMediaAssetRepository, MediaAssetRepository>();
            builder.Services.AddScoped<IUploadRepository, UploadRepository>();
            builder.Services.AddScoped<ITranscodeJobRepository, TranscodeJobRepository>();
            builder.Services.AddScoped<IWatchHistoryRepository, WatchHistoryRepository>();
            builder.Services.AddScoped<IAuthRepository, AuthRepository>();


            builder.Services.AddScoped<IMovieService, MovieService>();
            builder.Services.AddScoped<ISeriesService, SeriesService>();
            builder.Services.AddScoped<ISeasonService, SeasonService>();
            builder.Services.AddScoped<IEpisodeService, EpisodeService>();
            builder.Services.AddScoped<IGenreService, GenreService>();
            builder.Services.AddScoped<IMediaAssetService, MediaAssetService>();
            builder.Services.AddScoped<ITranscodeJobService, TranscodeJobService>();
            builder.Services.AddScoped<IWatchHistoryService, WatchHistoryServcie>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();

            builder.Services.AddScoped<IVideoService, VideoService>();
            builder.Services.AddScoped<IUploadService, UploadService>();

            builder.Services.AddScoped<IVideoPathService, VideoPathService>();
            builder.Services.AddScoped<IMediaFileService, MediaFileService>();

            builder.Services.AddScoped<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();

            builder.Services.AddScoped<DatabaseCookieEvents>();

            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "CL.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Lax;

                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;

                    options.EventsType = typeof(DatabaseCookieEvents);
                });

            builder.Services.AddAuthorization();

            builder.Services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-CSRF-TOKEN";

                options.Cookie.Name = "CL.Csrf";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });

            // Add the filter to your existing AddControllers registration.
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy("auth", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        }));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.UseRequestInterceptor("""
                        (request) => {
                            const method = (request.method || 'GET').toUpperCase();
                            const url = new URL(request.url, window.location.href);

                            if (url.origin !== window.location.origin ||
                                !url.pathname.startsWith('/api/') ||
                                ['GET', 'HEAD', 'OPTIONS', 'TRACE'].includes(method)) {
                                return request;
                            }

                            return fetch('/api/Auth/Csrf', { credentials: 'same-origin' })
                                .then(response => {
                                    if (!response.ok) {
                                        throw new Error('CSRF token request failed: ' + response.status);
                                    }

                                    return response.json();
                                })
                                .then(({ token }) => {
                                    request.headers = request.headers || {};
                                    request.headers['X-CSRF-TOKEN'] = token;
                                    return request;
                                });
                        }
                        """.ReplaceLineEndings(" "));
                });

                await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
                AppDbContext context = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                IVideoPathService videoPathService = scope.ServiceProvider
                    .GetRequiredService<IVideoPathService>();

                IPasswordHasher<UserEntity> passwordHasher = scope.ServiceProvider
                    .GetRequiredService<IPasswordHasher<UserEntity>>();

                string? demoAdminPassword = app.Environment.IsDevelopment()
                    ? app.Configuration["DemoAdmin:Password"]
                    : null;

                await DataSeeder.SeedAsync(context, videoPathService, passwordHasher, demoAdminPassword);
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors("Angular");

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
