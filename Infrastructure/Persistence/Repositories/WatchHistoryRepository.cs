using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Data.Sqlite;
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
            //IQueryable<WatchProgressEntity> userProgress = context.WatchProgresses
            //    .AsNoTracking()
            //    .Where(progress => progress.UserId == userId);

            //var query =
            //    from episode in context.Episodes.AsNoTracking()
            //    where episode.Season.SeriesId == seriesId

            //    join progress in userProgress
            //        on (int?)episode.Id
            //        equals progress.MediaAsset.EpisodeId
            //        into progressGroup

            //    from progress in progressGroup.DefaultIfEmpty()

            //    orderby
            //        episode.Season.SeasonNumber,
            //        episode.EpisodeNumber,
            //        episode.Id

            //    select new EpisodeWatchStateDto
            //    {
            //        EpisodeId = episode.Id,

            //        State = progress == null
            //            ? (WatchState?)null
            //            : progress.IsCompleted
            //                ? WatchState.Completed
            //                : WatchState.Watching
            //    };

            //return await query.ToListAsync(ct);

            //var query = context.MediaAssets
            //    .AsNoTracking().Where(m => m.EpisodeId != null);

            //return await query.Where(m => m.Episode.Season.SeriesId == seriesId)
            //    .Select(m => new
            //    {
            //        EpisodeId = m.EpisodeId.Value,
            //        State = m.WatchProgress
            //            .Where(p => p.UserId == userId)
            //            .Select(p => (WatchState?)(p.IsCompleted ? WatchState.Completed : WatchState.Watching))
            //            .FirstOrDefault()
            //    })
            //    .ToDictionaryAsync(
            //        item => item.EpisodeId,
            //        item => item.State,
            //        ct);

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

        public async Task<(int Position, int Duration)?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct)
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
                    .Select(progress => (int?)progress.PositionInSeconds)
                    .SingleOrDefault()
            })
            .SingleOrDefaultAsync(ct);

            if (data is null || data.Duration is null)
            {
                return null;
            }

            return (data.Position ?? 0, data.Duration.Value);
        }

        public async Task<(List<WatchStateEntity> Items,int TotalCount)> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct)
        {
            IQueryable<WatchStateEntity> query = context.WatchStates
                .AsNoTracking()
                .Include(w => w.Title)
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

            return (items, totalCount);
        }

        public async Task SetStateAsync(int userId, int titleId, WatchState state, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            await SaveWatchStateAsync(userId, titleId, state, now, ct);

            //int updated = await context.WatchStates
            //.Where(item =>
            //    item.UserId == userId &&
            //    item.TitleId == titleId)
            //.ExecuteUpdateAsync(setters => setters
            //    .SetProperty(item => item.State, state)
            //    .SetProperty(item => item.UpdatedAt, now), ct);

            //if (updated > 0)
            //{
            //    return;
            //}

            //WatchStateEntity entity = new()
            //{
            //    UserId = userId,
            //    TitleId = titleId,
            //    State = state,
            //    UpdatedAt = now
            //};

            //context.WatchStates.Add(entity);

            //try
            //{
            //    await context.SaveChangesAsync(ct);
            //}
            //catch (DbUpdateException exception)
            //    when (exception.InnerException is SqliteException
            //    {
            //        SqliteExtendedErrorCode: 2067
            //    })
            //{
            //    context.Entry(entity).State = EntityState.Detached;

            //    updated = await context.WatchStates
            //        .Where(item =>
            //            item.UserId == userId &&
            //            item.TitleId == titleId)
            //        .ExecuteUpdateAsync(setters => setters
            //            .SetProperty(item => item.State, state)
            //            .SetProperty(item => item.UpdatedAt, now), ct);

            //    if (updated == 0)
            //    {
            //        throw;
            //    }
            //}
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

        private async Task<WatchState> GetCurrentMovieStateAsync(
            int userId,
            int mediaAssetId,
            CancellationToken ct)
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

        private async Task<WatchState> GetCurrentSeriesStateAsync(
            int userId,
            int titleId,
            CancellationToken ct)
                {
                    IQueryable<EpisodeEntity> readyEpisodes = context.Episodes
                        .Where(episode =>
                            episode.Season.Series.TitleId == titleId &&
                            episode.MediaAsset.Status == MediaAssetStatus.Ready);

                    bool hasEpisodes = await readyEpisodes.AnyAsync(ct);

                    if (!hasEpisodes)
                    {
                        return WatchState.Watching;
                    }

                    bool hasIncompleteEpisodes = await readyEpisodes
                        .AnyAsync(episode =>
                            !episode.MediaAsset.WatchProgress.Any(progress =>
                                progress.UserId == userId &&
                                progress.IsCompleted), ct);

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
