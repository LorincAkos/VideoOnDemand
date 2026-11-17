using Application.DTOs.WatchHistory;
using Application.Models.QueryResults;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IWatchHistoryRepository
    {
        Task<int?> GetMovieTitleIdAsync(int movieId, CancellationToken ct);
        Task<int?> GetSeriesTitleIdAsync(int seriesId, CancellationToken ct);
        Task<WatchState?> GetStateAsync(int userId, int titleId, CancellationToken ct);
        Task<Dictionary<int, WatchState?>> GetEpisodeStatesAsync(int userId, int seriesId, CancellationToken ct);
        Task<int?> GetLastWatchedEpisodeIdAsync(int userId, int seriesId, CancellationToken ct);
        Task<ProgressResult?> GetProgressAsync(int userId, int mediaAssetId, CancellationToken ct);
        Task<FilteredMediaResult<WatchStateEntity>> GetRangeAsync(int userId, WatchListSearchDto search, CancellationToken ct);
        Task<bool> SetStateAsync(int userId, int titleId, WatchState state, DateTime updatedAt, CancellationToken ct);
        Task AddStateAsync(WatchStateEntity entity, CancellationToken ct);
        Task<bool> SaveProgressAsync(int userId, int mediaAssetId, int positionInSeconds, bool ended, CancellationToken ct);
    }
}
