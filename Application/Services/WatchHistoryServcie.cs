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
        public async Task<MovieWatchStateDto?> GetMovieStateAsync(
        int userId,
        int movieId,
        CancellationToken cancellationToken)
        {
            var titleId = await watchHistoryRepository.GetMovieTitleIdAsync(
                movieId,
                cancellationToken);

            if (titleId is null)
            {
                return null;
            }

            var state = await watchHistoryRepository.GetStateAsync(
                userId,
                titleId.Value,
                cancellationToken);

            return new MovieWatchStateDto
            {
                State = state
            };
        }

        public async Task<SeriesWatchStateDto?> GetSeriesStateAsync(
            int userId,
            int seriesId,
            CancellationToken cancellationToken)
        {
            var titleId = await watchHistoryRepository.GetSeriesTitleIdAsync(
                seriesId,
                cancellationToken);

            if (titleId is null)
            {
                return null;
            }

            var state = await watchHistoryRepository.GetStateAsync(
                userId,
                titleId.Value,
                cancellationToken);

            var episodes = await watchHistoryRepository.GetEpisodeStatesAsync(
                userId,
                seriesId,
                cancellationToken);

            var lastWatchedEpisodeId =
                await watchHistoryRepository.GetLastWatchedEpisodeIdAsync(
                    userId,
                    seriesId,
                    cancellationToken);

            return new SeriesWatchStateDto
            {
                State = state,
                Episodes = episodes,
                LastWatchedEpisodeId = lastWatchedEpisodeId
            };
        }

        public Task<WatchProgressDto?> GetProgressAsync(
            int userId,
            int mediaAssetId,
            CancellationToken cancellationToken)
        {
            return watchHistoryRepository.GetProgressAsync(
                userId,
                mediaAssetId,
                cancellationToken);
        }

        public Task<PagedResultDto<WatchListItemDto>> GetRangeAsync(
            int userId,
            WatchListSearchDto search,
            CancellationToken cancellationToken)
        {
            if (search.State is not WatchState state)
            {
                throw new ArgumentException("Watch state is required.");
            }

            ValidateState(state);

            if (
                search.PageIndex < 0 ||
                search.PageIndex > 1_000_000 ||
                search.PageSize < 1 ||
                search.PageSize > 100)
            {
                throw new ArgumentException("Invalid pagination.");
            }

            return watchHistoryRepository.GetRangeAsync(
                userId,
                search,
                cancellationToken);
        }

        public async Task<bool> SetMovieStateAsync(
            int userId,
            int movieId,
            WatchState state,
            CancellationToken cancellationToken)
        {
            ValidateState(state);

            var titleId = await watchHistoryRepository.GetMovieTitleIdAsync(
                movieId,
                cancellationToken);

            if (titleId is null)
            {
                return false;
            }

            await watchHistoryRepository.SetStateAsync(
                userId,
                titleId.Value,
                state,
                cancellationToken);

            return true;
        }

        public async Task<bool> SetSeriesStateAsync(
            int userId,
            int seriesId,
            WatchState state,
            CancellationToken cancellationToken)
        {
            ValidateState(state);

            var titleId = await watchHistoryRepository.GetSeriesTitleIdAsync(
                seriesId,
                cancellationToken);

            if (titleId is null)
            {
                return false;
            }

            await watchHistoryRepository.SetStateAsync(
                userId,
                titleId.Value,
                state,
                cancellationToken);

            return true;
        }

        public Task<bool> SaveProgressAsync(
            int userId,
            int mediaAssetId,
            WatchProgressUpdateDto dto,
            CancellationToken cancellationToken)
        {
            if (
                dto.PositionInSeconds is not int position ||
                position < 0)
            {
                throw new ArgumentException("Invalid playback position.");
            }

            return watchHistoryRepository.SaveProgressAsync(
                userId,
                mediaAssetId,
                position,
                dto.Ended,
                cancellationToken);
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
