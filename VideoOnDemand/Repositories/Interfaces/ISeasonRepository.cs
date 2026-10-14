using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface ISeasonRepository
    {
        public Task<SeasonEntity?> GetByIdAsync(int id);
        public Task<List<SeasonEntity>> GetRangeBySeriesIdAsync(int seriesId);
        public Task AddAsync(SeasonEntity enitty);
        public Task SaveUpdateAsync();
        public Task<bool> DeleteAsync(int id);
        public Task<bool> ExistAsync(int id);

    }
}
