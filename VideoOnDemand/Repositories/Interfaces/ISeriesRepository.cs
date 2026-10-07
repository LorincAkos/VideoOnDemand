using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface ISeriesRepository
    {
        public Task<List<SeriesEntity>> GetRangeAsync(HighlightType highlightType);
        public Task<SeriesEntity?> GetAsync(int id);
        public Task AddAsync(SeriesEntity entity);
        public Task UpdateAsync(SeriesEntity entity);
        public Task DeleteAsync(SeriesEntity entity);
        public Task<bool> ExistAsync(int id);
    }
}
