using Domain.Entities;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<TitleEntity> Titles { get; set; }
        public DbSet<MovieEntity> Movies { get; set; }
        public DbSet<SeriesEntity> Series { get; set; }
        public DbSet<SeasonEntity> Seasons { get; set; }
        public DbSet<EpisodeEntity> Episodes { get; set; }
        public DbSet<MediaAssetEntity> MediaAssets { get; set; }
        public DbSet<UploadSessionEntity> UploadSessions { get; set; }
        public DbSet<UploadedChunkEntity> UploadedChunks { get; set; }
        public DbSet<TranscodeJobEntity> TranscodeJobs { get; set; }
        public DbSet<GenreEntity> Genres { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<WatchStateEntity> WatchStates { get; set; }
        public DbSet<WatchProgressEntity> WatchProgresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TitleEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasMany(x => x.Genres)
                    .WithMany(genre => genre.Titles);
            });

            modelBuilder.Entity<GenreEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.Name)
                    .IsUnique();

                entity.Property(x => x.Name)
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<MovieEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.TitleEntity)
                    .WithOne(title => title.Movie)
                    .HasForeignKey<MovieEntity>(x => x.TitleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SeriesEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.TitleEntity)
                    .WithOne(title => title.Series)
                    .HasForeignKey<SeriesEntity>(x => x.TitleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SeasonEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => new
                {
                    x.SeriesId,
                    x.SeasonNumber
                }).IsUnique();

                entity.HasOne(x => x.Series)
                    .WithMany(series => series.Seasons)
                    .HasForeignKey(x => x.SeriesId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<EpisodeEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => new
                {
                    x.SeasonId,
                    x.EpisodeNumber
                }).IsUnique();

                entity.HasOne(x => x.Season)
                    .WithMany(season => season.Episodes)
                    .HasForeignKey(x => x.SeasonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MediaAssetEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.Movie)
                    .WithOne(movie => movie.MediaAsset)
                    .HasForeignKey<MediaAssetEntity>(x => x.MovieId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Episode)
                    .WithOne(episode => episode.MediaAsset)
                    .HasForeignKey<MediaAssetEntity>(x => x.EpisodeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TranscodeJobEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.MediaAsset)
                    .WithMany(asset => asset.TranscodeJobs)
                    .HasForeignKey(x => x.MediaAssetId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UploadSessionEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.MediaAsset)
                    .WithOne(asset => asset.UploadSession)
                    .HasForeignKey<UploadSessionEntity>(x => x.MediaAssetId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UploadedChunkEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => new
                {
                    x.UploadSessionId,
                    x.ChunkIndex
                }).IsUnique();

                entity.HasOne(x => x.UploadSession)
                    .WithMany(session => session.Chunks)
                    .HasForeignKey(x => x.UploadSessionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.Email)
                    .IsUnique();

                entity.HasIndex(x => x.NormalizedEmail)
                    .IsUnique();

                entity.Property(x => x.Email)
                    .HasMaxLength(254);

                entity.Property(x => x.NormalizedEmail)
                    .HasMaxLength(254);

                entity.Property(x => x.DisplayName)
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<WatchStateEntity>(entity =>
            {
                entity.HasKey(x => new
                {
                    x.UserId,
                    x.TitleId
                });

                entity.HasIndex(x => new
                {
                    x.UserId,
                    x.State,
                    x.UpdatedAt
                });

                entity.HasOne(x => x.User)
                    .WithMany(user => user.WatchState)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Title)
                    .WithMany(title => title.WatchState)
                    .HasForeignKey(x => x.TitleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<WatchProgressEntity>(entity =>
            {
                entity.HasKey(x => new
                {
                    x.UserId,
                    x.MediaAssetId
                });

                entity.HasIndex(x => new
                {
                    x.UserId,
                    x.LastWatchedAt
                });

                entity.HasOne(x => x.User)
                    .WithMany(user => user.WatchProgress)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.MediaAsset)
                    .WithMany(asset => asset.WatchProgress)
                    .HasForeignKey(x => x.MediaAssetId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTime>()
                .HaveConversion<UtcDateTimeConverter>();
        }

    }
}
