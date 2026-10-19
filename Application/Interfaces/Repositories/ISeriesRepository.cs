using Domain.Enums;
using Domain.Entities;
using Application.DTOs.Series;

namespace Application.Interfaces.Repositories
{
    public interface ISeriesRepository
    {
        public Task<SeriesEntity?> GetAsync(int id);
        public Task<List<SeriesEntity>> GetRangeAsync(HighlightType highlight, string[]? genreNames);
        public Task<List<SeriesListDto>> GetListAsync();
        public Task AddAsync(SeriesEntity entity);
        public Task SaveUpdateAsync();
        public Task<bool> DeleteAsync(int id);
        public Task<bool> ExistAsync(int id);
    }
}
