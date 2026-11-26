using Application.DTOs.Catalog;
using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Models.QueryResults;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class WatchHistoryServcie(IWatchHistoryRepository watchHistoryRepository) : IWatchHistoryService
    {
        public async Task<MovieWatchStateDto?> GetMovieStateAsync(int userId, int movieId, CancellationToken ct)
        {
            int? titleId = await watchHistoryRepository.GetMovieTitleIdAsync(movieId, ct);

            if (titleId is null)
            {
                return null;
            }

            WatchState? state = await watchHistoryRepository.GetStateAsync(userId, titleId.Value, ct);

            if (state is null)
            {
                return new MovieWatchStateDto
                {
                    State = WatchState.None
                };
            }
            return new MovieWatchStateDto
            {
                State = state
            };
        }

        public async Task<SeriesWatchStateDto?> GetSeriesStateAsync(int userId, int seriesId, CancellationToken ct)
        {
            int? titleId = await watchHistoryRepository.GetSeriesTitleIdAsync(seriesId, ct);

            if (titleId is null)
            {
                return null;
            }

            WatchState? state = await watchHistoryRepository.GetStateAsync(userId, titleId.Value, ct);

            Dictionary<int, WatchState?> episodesStates = await watchHistoryRepository.GetEpisodeStatesAsync(userId, seriesId, ct);
            List<EpisodeWatchStateDto> episodes = [.. episodesStates.Select(e => new EpisodeWatchStateDto { EpisodeId = e.Key, State = e.Value })];

            int? lastWatchedEpisodeId = await watchHistoryRepository.GetLastWatchedEpisodeIdAsync(userId, seriesId, ct);

            return new SeriesWatchStateDto
            {
                State = state,
                Episodes = episodes,
                LastWatchedEpisodeId = lastWatchedEpisodeId
            };
        }

        public async Task<WatchProgressDto> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct)
        {
            ProgressResult? result = await watchHistoryRepository.GetProgressAsync(userId, mediaAssetId, ct);

            if (result is null || result.Duration is null)
            {
                return new WatchProgressDto
                {
                    PositionInSeconds = 0,
                };
            }

            return new WatchProgressDto
            {
                PositionInSeconds = Math.Clamp(
                    result.Position,
                    0,
                    Math.Max(0, result.Duration!.Value))
            };
        }

        public async Task<PagedResultDto<CatalogDto>> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct)
        {

            ValidateState(search.State);

            if (search.PageIndex < 0
                || search.PageIndex > 1_000_000
                || search.PageSize < 1
                || search.PageSize > 100)
            {
                throw new ArgumentException("Invalid pagination.");
            }

            FilteredMediaResult<WatchStateEntity> result = await watchHistoryRepository.GetRangeAsync(userId, search, ct);

            return new()
            {
                Items = [.. result.FilteredItems.Select(e => new CatalogDto
                {
                    Id = e.Title.Movie != null ? e.Title.Movie.Id : e.Title.Series!.Id,
                    Type = e.Title.Type,
                    Title = e.Title.Title,
                    ImageUrl = e.Title.ImageUrl,
                    ReleaseDate = e.Title.ReleaseDate,
                })],
                TotalCount = result.TotalCount,
            };
        }

        public async Task<bool> SetMovieStateAsync(int userId, int movieId, WatchState state, CancellationToken ct)
        {
            ValidateState(state);

            int? id = await watchHistoryRepository.GetMovieTitleIdAsync(movieId, ct);

            if (id is not int titleId)
            {
                return false;
            }

            DateTime updatedAt = DateTime.UtcNow;
            UpsertStateAsync(userId, titleId, state, updatedAt, ct);

            return true;
        }

        public async Task<bool> SetSeriesStateAsync(int userId, int seriesId, WatchState state, CancellationToken ct)
        {
            ValidateState(state);

            int? id = await watchHistoryRepository.GetSeriesTitleIdAsync(seriesId, ct);

            if (id is not int titleId)
            {
                return false;
            }

            DateTime updatedAt = DateTime.UtcNow;
            UpsertStateAsync(userId, titleId, state, updatedAt, ct);

            return true;
        }

        public async Task<bool> SaveProgressAsync(int userId, int mediaAssetId, WatchProgressUpdateDto dto, CancellationToken ct)
        {
            if (dto.PositionInSeconds is not int position || position < 0)
            {
                throw new ArgumentException("Invalid playback position.");
            }

            SaveProgressResult? result = await watchHistoryRepository.GetSaveProgressDataAsync(mediaAssetId, ct);

            if (result is null || result.DurationInSeconds is null)
            {
                return false;
            }

            int calculatedPosition = Math.Clamp(
                position,
                0,
                Math.Max(0, result.DurationInSeconds.Value));

            DateTime now = DateTime.UtcNow;

            if (!await watchHistoryRepository.SetWatchProgressAsync(userId, mediaAssetId, calculatedPosition, dto.Ended, now, ct))
            {
                WatchProgressEntity entity = new()
                {
                    UserId = userId,
                    MediaAssetId = mediaAssetId,
                    PositionInSeconds = calculatedPosition,
                    IsCompleted = dto.Ended,
                    LastWatchedAt = now,
                };
                await watchHistoryRepository.AddWatchProgressAsync(entity, ct);
            }

            WatchState state = result.IsMovie
                ? await watchHistoryRepository.GetCurrentMovieStateAsync(userId, mediaAssetId, ct)
                : await watchHistoryRepository.GetCurrentSeriesStateAsync(userId, result.TitleId, ct);

            UpsertStateAsync(userId, result.TitleId, state, now, ct);

            return true;
        }

        private static void ValidateState(WatchState state)
        {
            if (!Enum.IsDefined(state))
            {
                throw new ArgumentException("Invalid watch state.");
            }
        }

        private async void UpsertStateAsync(int userId, int titleId, WatchState state, DateTime updatedAt, CancellationToken ct)
        {
            if (!await watchHistoryRepository.SetStateAsync(userId, titleId, state, updatedAt, ct))
            {
                WatchStateEntity entity = new()
                {
                    UserId = userId,
                    TitleId = titleId,
                    State = state,
                    UpdatedAt = updatedAt,
                };

                await watchHistoryRepository.AddStateAsync(entity, ct);
            }
        }
    }
}
