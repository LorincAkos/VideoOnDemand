using VideoOnDemand.Models.DTOs.Series;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Services.Interfaces
{
    public interface ISeriesService
    {
        public Task<List<SeriesDto>> GetRangeAsync(HighlightType highlightType);
        public Task<SeriesDto?> GetAsync(int id);
        public Task AddAsync(SeriesAddDto dto);
        public Task UpdateAsync(SeriesUpdateDto dto);
        public Task DeleteAsync(SeriesCatalogDto entity);
    }
}
