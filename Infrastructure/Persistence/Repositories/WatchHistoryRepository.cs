using Application.DTOs.WatchHistory;
using Application.Interfaces.Repositories;
using Application.Models.QueryResults;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories
{
    public class WatchHistoryRepository(AppDbContext context) : IWatchHistoryRepository
    {
        public async Task<int?> GetMovieTitleIdAsync(int movieId, CancellationToken ct)
        {
            return await context.Movies
                .AsNoTracking()
                .Where(movie => movie.Id == movieId)
                .Select(movie => movie.TitleId)
                .SingleOrDefaultAsync(ct);
        }

        public async Task<int?> GetSeriesTitleIdAsync(int seriesId, CancellationToken ct)
        {
            return await context.Series
                .AsNoTracking()
                .Where(series => series.Id == seriesId)
                .Select(series => series.TitleId)
                .SingleOrDefaultAsync(ct);
        }

        public async Task<WatchState?> GetStateAsync(int userId, int titleId, CancellationToken ct)
        {
            return await context.WatchStates
                .AsNoTracking()
                .Where(watchState =>
                    watchState.UserId == userId
                    && watchState.TitleId == titleId)
                .Select(watchState => watchState.State)
                .SingleOrDefaultAsync(ct);
        }

        public async Task<Dictionary<int, WatchState?>> GetEpisodeStatesAsync(int userId, int seriesId, CancellationToken ct)
        {
            return await context.Episodes
                .AsNoTracking()
                .Where(e => e.Season.SeriesId == seriesId)
                .Select(e => new
                {
                    EpisodeId = e.Id,
                    State = e.MediaAsset.WatchProgress
                        .Where(p => p.UserId == userId)
                        .Select(p => (WatchState?)(p.IsCompleted ? WatchState.Completed : WatchState.Watching))
                        .FirstOrDefault()
                })
                .ToDictionaryAsync(
                    item => item.EpisodeId,
                    item => item.State,
                    ct);

        }

        public Task<int?> GetLastWatchedEpisodeIdAsync(int userId, int seriesId, CancellationToken ct)
        {
            return context.WatchProgresses
                .AsNoTracking()
                .Where(progress =>
                    progress.UserId == userId
                    && progress.MediaAsset.Episode != null
                    && progress.MediaAsset.Episode.Season.SeriesId == seriesId)
                .OrderByDescending(progress => progress.LastWatchedAt)
                .ThenByDescending(progress => progress.Id)
                .Select(progress => progress.MediaAsset.EpisodeId)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<ProgressResult?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct)
        {
            var data = await context.MediaAssets
            .AsNoTracking()
            .Where(asset =>
                asset.Id == mediaAssetId &&
                !asset.IsDeleting &&
                (asset.Movie != null || asset.Episode != null))
            .Select(asset => new
            {
                Duration = asset.Movie != null
                    ? asset.Movie.DurationInSeconds
                    : asset.Episode!.DurationInSeconds,

                Position = asset.WatchProgress
                    .Where(progress => progress.UserId == userId)
                    .Select(progress => progress.PositionInSeconds)
                    .SingleOrDefault()
            })
            .SingleOrDefaultAsync(ct);

            if (data is null || data.Duration is null)
            {
                return null;
            }

            return new(data.Position, data.Duration.Value);
        }

        public async Task<FilteredMediaResult<WatchStateEntity>> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct)
        {
            IQueryable<WatchStateEntity> query = context.WatchStates
                .AsNoTracking()
                .Where(watchState =>
                    watchState.UserId == userId
                    && watchState.State == search.State
                    && ((watchState.Title.Type == TitleType.Series && watchState.Title.Series != null)
                        || (watchState.Title.Type == TitleType.Movie && watchState.Title.Movie != null)));

            int totalCount = await query.CountAsync(ct);

            List<WatchStateEntity> items = await query
                .Include(w => w.Title)
                .Include(w => w.Title.Series)
                .Include(w => w.Title.Movie)
                .OrderByDescending(watchState => watchState.UpdatedAt)
                .ThenByDescending(watchState => watchState.Id)
                .Skip(search.PageIndex * search.PageSize)
                .Take(search.PageSize)
                .ToListAsync(ct);

            return new(items, totalCount);
        }

        public async Task<bool> SetStateAsync(int userId, int titleId, WatchState state, DateTime updatedAt, CancellationToken ct)
        {
            //await SaveWatchStateAsync(userId, titleId, state, now, ct);

            return await context.WatchStates
            .Where(item =>
                item.UserId == userId
                && item.TitleId == titleId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.State, state)
                .SetProperty(item => item.UpdatedAt, updatedAt), ct) > 0;
        }
        public async Task AddStateAsync(WatchStateEntity entity, CancellationToken ct)
        {
            context.WatchStates.Add(entity);

            await context.SaveChangesAsync(ct);
        }

        public async Task<bool> SaveProgressAsync(int userId, int mediaAssetId, int positionInSeconds, bool ended, CancellationToken ct)
        {
            await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(ct);

            var asset = await context.MediaAssets
                .AsNoTracking()
                .Where(asset =>
                    asset.Id == mediaAssetId
                    && !asset.IsDeleting
                    && (asset.Movie != null || asset.Episode != null))
                .Select(asset => new
                {
                    TitleId = asset.Movie != null
                        ? asset.Movie.TitleId
                        : asset.Episode!.Season.Series.TitleId,

                    DurationInSeconds = asset.Movie != null
                        ? asset.Movie.DurationInSeconds
                        : asset.Episode!.DurationInSeconds,

                    IsMovie = asset.Movie != null
                })
                .SingleOrDefaultAsync(ct);

            if (asset is null || asset.DurationInSeconds is null)
            {
                return false;
            }

            int position = Math.Clamp(
                positionInSeconds,
                0,
                Math.Max(0, asset.DurationInSeconds.Value));

            DateTime now = DateTime.UtcNow;

            await SaveWatchProgressAsync(userId, mediaAssetId, position, ended, now, ct);

            WatchState state = asset.IsMovie
                ? await GetCurrentMovieStateAsync(userId, mediaAssetId, ct)
                : await GetCurrentSeriesStateAsync(userId, asset.TitleId, ct);

            await SaveWatchStateAsync(userId, asset.TitleId, state, now, ct);

            await transaction.CommitAsync(ct);

            return true;
        }

        private async Task<WatchState> GetCurrentMovieStateAsync(int userId, int mediaAssetId, CancellationToken ct)
        {
            bool isCompleted = await context.WatchProgresses
                .Where(progress =>
                    progress.UserId == userId &&
                    progress.MediaAssetId == mediaAssetId)
                .Select(progress => progress.IsCompleted)
                .SingleAsync(ct);

            return isCompleted
                ? WatchState.Completed
                : WatchState.Watching;
        }

        private async Task<WatchState> GetCurrentSeriesStateAsync(int userId, int titleId, CancellationToken ct)
        {
            IQueryable<EpisodeEntity> readyEpisodes = context.Episodes
                .Where(episode =>
                    episode.Season.Series.TitleId == titleId
                    && episode.MediaAsset.Status == MediaAssetStatus.Ready);

            bool hasEpisodes = await readyEpisodes.AnyAsync(ct);

            if (!hasEpisodes)
            {
                return WatchState.Watching;
            }

            bool hasIncompleteEpisodes = await readyEpisodes
                .AnyAsync(episode =>
                    !episode.MediaAsset.WatchProgress.Any(progress =>
                        progress.UserId == userId
                        && progress.IsCompleted), ct);

            return hasIncompleteEpisodes
                ? WatchState.Watching
                : WatchState.Completed;
        }

        private async Task SaveWatchStateAsync(int userId, int titleId, WatchState state, DateTime now, CancellationToken ct)
        {
            await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "WatchStates" ("UserId", "TitleId", "State", "UpdatedAt")
            VALUES ({userId}, {titleId}, {(int)state}, {now})
            ON CONFLICT ("UserId", "TitleId")
            DO UPDATE SET
                "State" = excluded."State",
                "UpdatedAt" = excluded."UpdatedAt"
            """, ct);
        }

        private async Task SaveWatchProgressAsync(int userId, int mediaAssetId, int position, bool ended, DateTime now, CancellationToken ct)
        {
            await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "WatchProgresses" ("UserId", "MediaAssetId", "PositionInSeconds", "IsCompleted", "LastWatchedAt")
            VALUES ({userId}, {mediaAssetId}, {position}, {ended}, {now})
            ON CONFLICT ("UserId", "MediaAssetId")
            DO UPDATE SET
                "PositionInSeconds" = excluded."PositionInSeconds",
                "IsCompleted" = excluded."IsCompleted",
                "LastWatchedAt" = excluded."LastWatchedAt"
            """, ct);
        }
    }
}
