using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Services.Interfaces
{
    public interface ISeasonService
    {
        public Task<SeasonDto?> GetByIdAsync(int id);
        public Task<List<SeasonDto>> GetRangeBySeriesIdAsync(int seriesId);
        public Task<bool> AddAsync(int seriesId, SeasonAddDto dto);
    }
}
