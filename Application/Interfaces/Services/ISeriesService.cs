using Application.DTOs.Series;

namespace Application.Interfaces.Services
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
