using Application.DTOs.Catalog;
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
        Task<MovieWatchStateDto?> GetMovieStateAsync(int userId, int movieId, CancellationToken ct);
        Task<SeriesWatchStateDto?> GetSeriesStateAsync(int userId, int seriesId, CancellationToken ct);
        Task<WatchProgressDto?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct);
        Task<PagedResultDto<CatalogDto>> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct);
        Task<bool> SetMovieStateAsync(int userId, int movieId, WatchState state, CancellationToken ct);
        Task<bool> SetSeriesStateAsync(int userId, int seriesId, WatchState state, CancellationToken ct);
        Task<bool> SaveProgressAsync(int userId, int mediaAssetId, WatchProgressUpdateDto dto, CancellationToken ct);
    }
}
