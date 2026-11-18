using Domain.Entities;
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
            modelBuilder.Entity<TitleEntity>().HasOne(t => t.Movie).WithOne(m => m.TitleEntity).HasForeignKey<MovieEntity>(m => m.TitleId);
            modelBuilder.Entity<TitleEntity>().HasOne(t => t.Series).WithOne(s => s.TitleEntity).HasForeignKey<SeriesEntity>(s => s.TitleId);
            modelBuilder.Entity<GenreEntity>().HasIndex(g => g.Name).IsUnique();
            modelBuilder.Entity<SeasonEntity>().HasIndex(x => new { x.SeriesId, x.SeasonNumber }).IsUnique();
            modelBuilder.Entity<EpisodeEntity>().HasIndex(x => new { x.SeasonId, x.EpisodeNumber }).IsUnique();
            modelBuilder.Entity<UserEntity>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<UserEntity>().Property(x => x.Email).HasMaxLength(254);
            modelBuilder.Entity<UserEntity>().HasIndex(x => x.NormalizedEmail).IsUnique();
            modelBuilder.Entity<UserEntity>().Property(x => x.NormalizedEmail).HasMaxLength(254);
            modelBuilder.Entity<UserEntity>().Property(x => x.DisplayName).HasMaxLength(100);

            modelBuilder.Entity<GenreEntity>().Property(x => x.Name).HasMaxLength(50);
            modelBuilder.Entity<MovieEntity>()
                .HasOne(m => m.MediaAsset)
                .WithOne(a => a.Movie)
                .HasForeignKey<MediaAssetEntity>(a => a.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EpisodeEntity>()
                .HasOne(e => e.MediaAsset)
                .WithOne(a => a.Episode)
                .HasForeignKey<MediaAssetEntity>(a => a.EpisodeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UploadSessionEntity>()
                .HasMany(x => x.Chunks)
                .WithOne(x => x.UploadSession)
                .HasForeignKey(x => x.UploadSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UploadedChunkEntity>()
                .HasIndex(x => new
                {
                    x.UploadSessionId,
                    x.ChunkIndex
                })
                .IsUnique();
            modelBuilder.Entity<UploadSessionEntity>()
                .HasOne(x => x.MediaAsset)
                .WithMany(x => x.UploadSessions)
                .HasForeignKey(x => x.MediaAssetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WatchStateEntity>(entity =>
            {
                entity.HasIndex(x => new
                {
                    x.UserId,
                    x.TitleId
                }).IsUnique();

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
                entity.HasIndex(x => new
                {
                    x.UserId,
                    x.MediaAssetId
                }).IsUnique();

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

    }
}
