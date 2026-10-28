using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IWatchHistoryRepository
    {
        Task<int?> GetMovieTitleIdAsync(
        int movieId,
        CancellationToken cancellationToken);

        Task<int?> GetSeriesTitleIdAsync(
            int seriesId,
            CancellationToken cancellationToken);

        Task<WatchState?> GetStateAsync(
            int userId,
            int titleId,
            CancellationToken cancellationToken);

        Task<List<EpisodeWatchStateDto>> GetEpisodeStatesAsync(
            int userId,
            int seriesId,
            CancellationToken cancellationToken);

        Task<int?> GetLastWatchedEpisodeIdAsync(
            int userId,
            int seriesId,
            CancellationToken cancellationToken);

        Task<WatchProgressDto?> GetProgressAsync(
            int userId,
            int mediaAssetId,
            CancellationToken cancellationToken);

        Task<PagedResultDto<WatchListItemDto>> GetRangeAsync(
            int userId,
            WatchListSearchDto search,
            CancellationToken cancellationToken);

        Task SetStateAsync(
            int userId,
            int titleId,
            WatchState state,
            CancellationToken cancellationToken);

        Task<bool> SaveProgressAsync(
            int userId,
            int mediaAssetId,
            int positionInSeconds,
            bool ended,
            CancellationToken cancellationToken);
    }
}
