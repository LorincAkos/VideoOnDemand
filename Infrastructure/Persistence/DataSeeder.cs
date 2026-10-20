using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            const int demoMediaAssetId = 1;

            // Prevent duplicate inserts
            if (await context.MediaAssets.AnyAsync(m => m.Id == demoMediaAssetId))
            {
                return;
            }

            var title = new TitleEntity
            {
                Title = "Demo Movie",
                Description = "Pre-transcoded demonstration movie.",
                Type = TitleType.Movie,
                ReleaseDate = new DateOnly(2026, 10, 15),
                ImageUrl = ""
            };

            var movie = new MovieEntity
            {
                TitleEntity = title,
                DurationInSeconds = 600
            };

            var mediaAsset = new MediaAssetEntity
            {
                Id = demoMediaAssetId,
                Movie = movie,
                OriginalExtension = ".mp4",
                Status = MediaAssetStatus.Ready,
            };

            context.MediaAssets.Add(mediaAsset);

            await context.SaveChangesAsync();
        }
    }
}
