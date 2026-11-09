using Application.DTOs.Catalog;
using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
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

        public async Task<WatchProgressDto?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct)
        {
            (int Position, int Duration)? data = await watchHistoryRepository.GetProgressAsync(userId, mediaAssetId, ct);

            if (data is null)
            {
                return null;
            }
            
            return new WatchProgressDto
            {
                PositionInSeconds = Math.Clamp(
                    data.Value.Position,
                    0,
                    Math.Max(0, data.Value.Duration))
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

            (List<WatchStateEntity> entities, int totalCount) = await watchHistoryRepository.GetRangeAsync(userId, search, ct);

            return new()
            {
                Items = [.. entities.Select(e => new CatalogDto
                {
                    Id = e.Title.Movie != null ? e.Title.Movie.Id : e.Title.Series.Id,
                    Type = e.Title.Type,
                    Title = e.Title.Title,
                    ImageUrl = e.Title.ImageUrl,
                    ReleaseDate = e.Title.ReleaseDate,
                })],
                TotalCount = totalCount,
            };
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
