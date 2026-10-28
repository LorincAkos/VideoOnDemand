using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IWatchHistoryService
    {
        Task<MovieWatchStateDto?> GetMovieStateAsync(
        int userId,
        int movieId,
        CancellationToken cancellationToken);

        Task<SeriesWatchStateDto?> GetSeriesStateAsync(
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

        Task<bool> SetMovieStateAsync(
            int userId,
            int movieId,
            WatchState state,
            CancellationToken cancellationToken);

        Task<bool> SetSeriesStateAsync(
            int userId,
            int seriesId,
            WatchState state,
            CancellationToken cancellationToken);

        Task<bool> SaveProgressAsync(
            int userId,
            int mediaAssetId,
            WatchProgressUpdateDto dto,
            CancellationToken cancellationToken);
    }
}
