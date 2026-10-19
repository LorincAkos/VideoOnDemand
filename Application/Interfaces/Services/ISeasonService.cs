using Application.DTOs.Season;

namespace Application.Interfaces.Services
{
    public interface ISeasonService
    {
        public Task<SeasonDto?> GetByIdAsync(int id);
        public Task<List<SeasonDto>> GetRangeBySeriesIdAsync(int seriesId);
        public Task<bool> AddAsync(int seriesId, SeasonAddDto dto);
        public Task<bool> UpdateAsync(int id, SeasonUpdateDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
