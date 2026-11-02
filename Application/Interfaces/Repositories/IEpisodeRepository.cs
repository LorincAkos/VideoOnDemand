using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IEpisodeRepository
    {
        public Task<EpisodeEntity?> GetByIdAsync(int id);
        public Task<List<EpisodeEntity>> GetRangeBySeasonIdAsync(int seasonId);
        public Task AddAsync(EpisodeEntity entity);
        public Task SaveUpdateAsync();
        public Task UpdateDurationAsync(int id, int duration);
        public Task<bool> DeleteAsync(int id);
    }
}
