using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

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

            List<EpisodeWatchStateDto> episodes = await watchHistoryRepository.GetEpisodeStatesAsync(userId, seriesId, ct);

            int? lastWatchedEpisodeId = await watchHistoryRepository.GetLastWatchedEpisodeIdAsync(userId, seriesId, ct);

            return new SeriesWatchStateDto
            {
                State = state,
                Episodes = episodes,
                LastWatchedEpisodeId = lastWatchedEpisodeId
            };
        }

        public Task<WatchProgressDto?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct)
        {
            return watchHistoryRepository.GetProgressAsync(userId, mediaAssetId, ct);
        }

        public Task<PagedResultDto<WatchListItemDto>> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct)
        {
            if (search.State is not WatchState state)
            {
                throw new ArgumentException("Watch state is required.");
            }

            ValidateState(state);

            if (search.PageIndex < 0
                || search.PageIndex > 1_000_000
                || search.PageSize < 1
                || search.PageSize > 100)
            {
                throw new ArgumentException("Invalid pagination.");
            }

            return watchHistoryRepository.GetRangeAsync(userId, search, ct);
        }

        public async Task<bool> SetMovieStateAsync(int userId, int movieId, WatchState state, CancellationToken ct)
        {
            ValidateState(state);

            int? titleId = await watchHistoryRepository.GetMovieTitleIdAsync(movieId, ct);

            if (titleId is null)
            {
                return false;
            }

            await watchHistoryRepository.SetStateAsync(userId, titleId.Value, state, ct);

            return true;
        }

        public async Task<bool> SetSeriesStateAsync(int userId, int seriesId, WatchState state, CancellationToken ct)
        {
            ValidateState(state);

            int? titleId = await watchHistoryRepository.GetSeriesTitleIdAsync(seriesId, ct);

            if (titleId is null)
            {
                return false;
            }

            await watchHistoryRepository.SetStateAsync(userId, titleId.Value, state, ct);

            return true;
        }

        public Task<bool> SaveProgressAsync(int userId, int mediaAssetId, WatchProgressUpdateDto dto, CancellationToken ct)
        {
            if (dto.PositionInSeconds is not int position || position < 0)
            {
                throw new ArgumentException("Invalid playback position.");
            }

            return watchHistoryRepository.SaveProgressAsync(userId, mediaAssetId, position, dto.Ended, ct);
        }

        private static void ValidateState(WatchState state)
        {
            if (!Enum.IsDefined(typeof(WatchState), state))
            {
                throw new ArgumentException("Invalid watch state.");
            }
        }
    }
}
