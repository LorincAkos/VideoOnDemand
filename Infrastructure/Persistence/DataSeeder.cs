using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class DataSeeder
    {
        public static async Task SeedAsync(
            AppDbContext context,
            IVideoPathService videoPathService,
            IPasswordHasher<UserEntity> passwordHasher,
            string? demoAdminPasswordHash)
        {
            if (!string.IsNullOrWhiteSpace(demoAdminPasswordHash))
            {
                await CreateDemoAdminAsync(context, passwordHasher, demoAdminPasswordHash);
            }

            if (!await context.MediaAssets.AnyAsync())
            {

                CreateDemoMovie(context, videoPathService);
                CreateDemoSeries(context, videoPathService);
                await context.SaveChangesAsync();
            }

            if (!await context.Genres.AnyAsync())
            {
                CreateGenres(context);
                await context.SaveChangesAsync();
            }
        }


        private static void CreateDemoMovie(AppDbContext context, IVideoPathService videoPathService)
        {
            const int demoMovieId = 1;

            TitleEntity title = new()
            {
                Title = "Demo Movie",
                Description = "Pre-transcoded demonstration movie.",
                Type = TitleType.Movie,
                ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow),
                ImageUrl = ""
            };

            MovieEntity movie = new()
            {
                Id = demoMovieId,
                TitleEntity = title,
                DurationInSeconds = 15
            };

            MediaAssetEntity mediaAsset = new()
            {
                MovieId = movie.Id,
                Movie = movie,
                OriginalExtension = ".mp4",
                Status = MediaAssetStatus.Ready
            };

            if (File.Exists(videoPathService.GetMasterPlaylistPath(mediaAsset)))
            {
                context.MediaAssets.Add(mediaAsset);
            }
        }

        private static void CreateDemoSeries(AppDbContext context, IVideoPathService videoPathService)
        {
            TitleEntity title = new()
            {
                Title = "Demo Series",
                Description = "Pre-transcoded demonstration series.",
                Type = TitleType.Series,
                ReleaseDate = DateOnly.FromDateTime(DateTime.UtcNow),
                ImageUrl = ""
            };

            SeriesEntity series = new()
            {
                Id = 1,
                TitleEntity = title,
            };

            SeasonEntity season = new()
            {
                Id = 1,
                Title = "Demo Season One",
                Description = "Pre-transcoded demonstration season.",
                SeasonNumber = 1,
                Series = series,
                SeriesId = series.Id,
            };

            EpisodeEntity[] episodes = [
                new() {
                    Id= 1,
                    EpisodeNumber = 1,
                    Description = "Pre-transcoded demonstration episode.",
                    Title = "Demo Epsidoe One",
                    DurationInSeconds = 15,
                    Season = season,
                    SeasonId = season.Id,
                },
                new() {
                    Id = 2,
                    EpisodeNumber = 2,
                    Description = "Pre-transcoded demonstration episode.",
                    Title = "Demo Epsidoe Two",
                    DurationInSeconds = 15,
                    Season = season,
                    SeasonId = season.Id,
                },
            ];

            foreach (EpisodeEntity episode in episodes)
            {
                MediaAssetEntity mediaAsset = new()
                {
                    EpisodeId = episode.Id,
                    Episode = episode,
                    OriginalExtension = ".mp4",
                    Status = MediaAssetStatus.Ready
                };

                if (File.Exists(videoPathService.GetMasterPlaylistPath(mediaAsset)))
                {
                    context.MediaAssets.Add(mediaAsset);
                }
            }
        }

        private static void CreateAdminUser(AppDbContext context, string demoAdminPasswordhash)
        {
            UserEntity user = new()
            {
                DisplayName = "Admin",
                Email = "admin@email.com",
                NormalizedEmail = "ADMIN@EMAIL.COM",
                PasswordHash = demoAdminPasswordhash,
                Role = UserRole.Admin,
            };

            context.Users.Add(user);
        }

        private static async Task CreateDemoAdminAsync(AppDbContext context, IPasswordHasher<UserEntity> passwordHasher, string password)
        {
            const string email = "admin@email.com";
            string normalizedEmail = email.ToUpperInvariant();

            if (await context.Users.AnyAsync(user => user.NormalizedEmail == normalizedEmail))
            {
                return;
            }

            UserEntity admin = new()
            {
                DisplayName = "Admin",
                Email = email,
                NormalizedEmail = normalizedEmail,
                Role = UserRole.Admin
            };

            admin.PasswordHash = passwordHasher.HashPassword(admin, password);
            context.Users.Add(admin);
        }

        private static void CreateGenres(AppDbContext context)
        {
            List<GenreEntity> genres =
            [
                new() { Name="Action" },
                new() {Name="Fantasy" },
                new() { Name = "Adventure" },
                new() { Name = "Sci-Fi" }
            ];

            foreach (GenreEntity genre in genres)
            {
                context.Genres.Add(genre);
            }
        }
    }
}
