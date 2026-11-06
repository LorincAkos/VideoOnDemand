using Domain.Entities;
using Application.DTOs.Series;

namespace Application.Interfaces.Repositories
{
    public interface ISeriesRepository
    {
        Task<SeriesEntity?> GetAsync(int id, CancellationToken ct);
        Task<List<SeriesEntity>> GetRangeAsync(SeriesSearchDto seriesSearch, CancellationToken ct);
        Task AddAsync(SeriesEntity entity, CancellationToken ct);
        Task SaveUpdateAsync(CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> ExistAsync(int id, CancellationToken ct);
    }
}
