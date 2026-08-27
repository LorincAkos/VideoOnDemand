using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<TitleEntity> Titles { get; set; }
        public DbSet<MovieEntity> Movies { get; set; }
        public DbSet<SeriesEntity> Series { get; set; }
        public DbSet<SeasonEntity> Seasons { get; set; }
        public DbSet<EpisodeEntity> Episodes { get; set; }
        public DbSet<MediaAssetEntity> MediaAssets { get; set; }
        public DbSet<TranscodeJobEntity> TranscodeJobs { get; set; }
        public DbSet<GenreEntity> Genres { get; set; }
    }
}
