using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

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

        public async Task<List<EpisodeWatchStateDto>> GetEpisodeStatesAsync(int userId, int seriesId, CancellationToken ct)
        {
            IQueryable<WatchProgressEntity> userProgress = context.WatchProgresses
                .AsNoTracking()
                .Where(progress => progress.UserId == userId);

            var query =
                from episode in context.Episodes.AsNoTracking()
                where episode.Season.SeriesId == seriesId

                join progress in userProgress
                    on (int?)episode.Id
                    equals progress.MediaAsset.EpisodeId
                    into progressGroup

                from progress in progressGroup.DefaultIfEmpty()

                orderby
                    episode.Season.SeasonNumber,
                    episode.EpisodeNumber,
                    episode.Id

                select new EpisodeWatchStateDto
                {
                    EpisodeId = episode.Id,

                    State = progress == null
                        ? (WatchState?)null
                        : progress.IsCompleted
                            ? WatchState.Completed
                            : WatchState.Watching
                };

            return await query.ToListAsync(ct);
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

        public async Task<WatchProgressDto?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct)
        {
            var asset = await context.MediaAssets
                .AsNoTracking()
                .Where(asset =>
                    asset.Id == mediaAssetId
                    && !asset.IsDeleting
                    && (asset.Movie != null || asset.Episode != null))
                .Select(asset => new
                {
                    DurationInSeconds = asset.Movie != null
                        ? asset.Movie.DurationInSeconds
                        : asset.Episode!.DurationInSeconds
                })
                .SingleOrDefaultAsync(ct);

            if (asset is null)
            {
                return null;
            }

            var progress = await context.WatchProgresses
                .AsNoTracking()
                .Where(progress =>
                    progress.UserId == userId
                    && progress.MediaAssetId == mediaAssetId)
                .Select(progress => new
                {
                    progress.PositionInSeconds,
                    progress.IsCompleted
                })
                .SingleOrDefaultAsync(ct);

            var position = 0;

            if (progress is not null)
            {
                position = Math.Clamp(
                    progress.PositionInSeconds,
                    0,
                    Math.Max(0, asset.DurationInSeconds ?? 0));
            }

            return new WatchProgressDto
            {
                PositionInSeconds = position
            };
        }

        public async Task<PagedResultDto<WatchListItemDto>> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct)
        {
            var state = search.State!.Value;

            var query = context.WatchStates
                .AsNoTracking()
                .Include(w => w.Title)
                .Where(watchState =>
                    watchState.UserId == userId
                    && watchState.State == state
                    && ((watchState.Title.Type == TitleType.Series && watchState.Title.Series != null)
                        || (watchState.Title.Type == TitleType.Movie && watchState.Title.Movie != null)));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(watchState => watchState.UpdatedAt)
                .ThenByDescending(watchState => watchState.Id)
                .Skip(search.PageIndex * search.PageSize)
                .Take(search.PageSize)
                .Select(watchState => new WatchListItemDto
                {
                    Id = watchState.Title.Type == TitleType.Series
                        ? watchState.Title.Series.Id
                        : watchState.Title.Movie.Id,

                    Type = watchState.Title.Type,

                    Title = watchState.Title.Title,

                    ImageUrl = watchState.Title.ImageUrl,
                    ReleaseDate = watchState.Title.ReleaseDate,

                })
                .ToListAsync(ct);

            return new PagedResultDto<WatchListItemDto>
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        public async Task SetStateAsync(int userId, int titleId, WatchState state, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "WatchStates"
                (
                    "UserId",
                    "TitleId",
                    "State",
                    "UpdatedAt"
                )
            VALUES
                (
                    {userId},
                    {titleId},
                    {(int)state},
                    {now}
                )
            ON CONFLICT ("UserId", "TitleId")
            DO UPDATE SET
                "State" = excluded."State",
                "UpdatedAt" = excluded."UpdatedAt"
            """, ct);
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

            if (asset is null)
            {
                return false;
            }

            var position = Math.Clamp(
                positionInSeconds,
                0,
                Math.Max(0, asset.DurationInSeconds ?? 0));

            var now = DateTime.UtcNow;

            await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "WatchProgresses"
                (
                    "UserId",
                    "MediaAssetId",
                    "PositionInSeconds",
                    "IsCompleted",
                    "LastWatchedAt"
                )
            VALUES
                (
                    {userId},
                    {mediaAssetId},
                    {position},
                    {ended},
                    {now}
                )
            ON CONFLICT ("UserId", "MediaAssetId")
            DO UPDATE SET
                "PositionInSeconds" = excluded."PositionInSeconds",
                "IsCompleted" =
                    "WatchProgresses"."IsCompleted"
                    OR excluded."IsCompleted",
                "LastWatchedAt" = excluded."LastWatchedAt"
            """, ct);

            WatchState state;

            if (asset.IsMovie)
            {
                bool isCompleted = await context.WatchProgresses
                    .AsNoTracking()
                    .Where(progress =>
                        progress.UserId == userId
                        && progress.MediaAssetId == mediaAssetId)
                    .Select(progress => progress.IsCompleted)
                    .SingleAsync(ct);

                state = asset.IsMovie && isCompleted
                    ? WatchState.Completed
                    : WatchState.Watching;
            }
            else
            {
                var episodes = await context.Episodes
                   .AsNoTracking()
                   .Where(e => e.Season.Series.TitleId == asset.TitleId &&
                        e.MediaAsset.Status == MediaAssetStatus.Ready)
                   .Select(e => new
                   {
                       HasProgress = context.WatchProgresses.Any(p =>
                           p.UserId == userId &&
                           p.MediaAssetId == e.MediaAsset.Id),

                       IsCompleted = context.WatchProgresses.Any(p =>
                           p.UserId == userId &&
                           p.MediaAssetId == e.MediaAsset.Id &&
                           p.IsCompleted)
                   })
                   .ToListAsync(ct);

                state = episodes.Count > 0 && episodes.All(e => e.IsCompleted)
                    ? WatchState.Completed
                    : WatchState.Watching;
            }

            await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "WatchStates"
                (
                    "UserId",
                    "TitleId",
                    "State",
                    "UpdatedAt"
                )
            VALUES
                (
                    {userId},
                    {asset.TitleId},
                    {(int)state},
                    {now}
                )
            ON CONFLICT ("UserId", "TitleId")
            DO UPDATE SET
                "State" = CASE
                WHEN {asset.IsMovie} AND "WatchStates"."State" = {(int)WatchState.Completed}
                    THEN {(int)WatchState.Completed}
                ELSE excluded."State"
            END,
                "UpdatedAt" = excluded."UpdatedAt"
            """, ct);

            await transaction.CommitAsync(ct);

            return true;
        }
    }
}
