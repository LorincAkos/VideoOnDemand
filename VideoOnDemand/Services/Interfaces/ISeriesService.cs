using VideoOnDemand.Models.DTOs.Movie;
using VideoOnDemand.Models.DTOs.Series;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Services.Interfaces
{
    public interface ISeriesService
    {
        public Task<SeriesDto?> GetAsync(int id);
        public Task<List<SeriesDto>> GetRangeAsync(SeriesSearchDto seriesSearchDto);
        public Task<List<SeriesListDto>> GetListAsync(SeriesSearchDto seriesSearchDto);
        public Task AddAsync(SeriesAddDto dto);
        public Task<bool> UpdateAsync(int id, SeriesUpdateDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
