using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface ISeasonRepository
    {
        Task<SeasonEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<SeasonEntity>> GetRangeBySeriesIdAsync(int seriesId, CancellationToken ct);
        Task AddAsync(SeasonEntity enitty, CancellationToken ct);
        Task SaveUpdateAsync(CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> ExistAsync(int id, CancellationToken ct);

    }
}
