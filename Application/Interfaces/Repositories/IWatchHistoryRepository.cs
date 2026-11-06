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
        Task<int?> GetMovieTitleIdAsync(int movieId, CancellationToken ct);
        Task<int?> GetSeriesTitleIdAsync(int seriesId, CancellationToken ct);
        Task<WatchState?> GetStateAsync(int userId, int titleId, CancellationToken ct);
        Task<List<EpisodeWatchStateDto>> GetEpisodeStatesAsync(int userId, int seriesId, CancellationToken ct);
        Task<int?> GetLastWatchedEpisodeIdAsync(int userId, int seriesId, CancellationToken ct);
        Task<WatchProgressDto?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct);
        Task<PagedResultDto<WatchListItemDto>> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct);
        Task SetStateAsync(int userId, int titleId, WatchState state, CancellationToken ct);
        Task<bool> SaveProgressAsync(int userId, int mediaAssetId, int positionInSeconds, bool ended, CancellationToken ct);
    }
}
