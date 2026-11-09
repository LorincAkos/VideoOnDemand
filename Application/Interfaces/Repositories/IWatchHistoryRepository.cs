using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IWatchHistoryRepository
    {
        Task<int?> GetMovieTitleIdAsync(int movieId, CancellationToken ct);
        Task<int?> GetSeriesTitleIdAsync(int seriesId, CancellationToken ct);
        Task<WatchState?> GetStateAsync(int userId, int titleId, CancellationToken ct);
        Task<Dictionary<int, WatchState?>> GetEpisodeStatesAsync(int userId, int seriesId, CancellationToken ct);
        Task<int?> GetLastWatchedEpisodeIdAsync(int userId, int seriesId, CancellationToken ct);
        Task<(int Position, int Duration)?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct);
        Task<(List<WatchStateEntity> Items, int TotalCount)> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct);
        Task SetStateAsync(int userId, int titleId, WatchState state, CancellationToken ct);
        Task<bool> SaveProgressAsync(int userId, int mediaAssetId, int positionInSeconds, bool ended, CancellationToken ct);
    }
}
