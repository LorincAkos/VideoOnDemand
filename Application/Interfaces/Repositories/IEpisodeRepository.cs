using Application.Enums;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IEpisodeRepository
    {
        Task<EpisodeEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<EpisodeEntity>> GetRangeBySeasonIdAsync(int seasonId, CancellationToken ct);
        Task AddAsync(EpisodeEntity entity, CancellationToken ct);
        Task SaveUpdateAsync(CancellationToken ct);
        Task UpdateDurationAsync(int id, int duration, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
