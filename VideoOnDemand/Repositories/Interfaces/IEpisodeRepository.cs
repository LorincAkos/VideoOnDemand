using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IEpisodeRepository
    {
        public Task<EpisodeEntity?> GetByIdAsync(int id);
        public Task<List<EpisodeEntity>> GetRangeBySeasonIdAsync(int seasonId);
        public Task AddAsync(EpisodeEntity entity);
    }
}
