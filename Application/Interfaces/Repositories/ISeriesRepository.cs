using Application.DTOs.Series;
using Application.Enums;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ISeriesRepository
    {
        Task<SeriesEntity?> GetAsync(int id, CancellationToken ct);
        Task<(List<SeriesEntity> Items, int TotalCount)> GetRangeAsync(SeriesSearchDto seriesSearch, CancellationToken ct);
        Task AddAsync(SeriesEntity entity, CancellationToken ct);
        Task SaveUpdateAsync(CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> ExistAsync(int id, CancellationToken ct);
        Task<Dictionary<int, MediaFileStatus>> GetMediaFileStatusesAsync(List<int> ids, CancellationToken ct);
    }
}
