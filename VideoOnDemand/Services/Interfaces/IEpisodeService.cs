using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Season;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IEpisodeService
    {
        public Task<EpisodeDto?> GetByIdAsync(int id);
        public Task<List<EpisodeDto>> GetRangeBySeasonIdAsync(int seasonId);
        public Task<bool> AddAsync(int seasonId, EpisodeAddDto dto);
        public Task<bool> UpdateAsync(int id, EpisodeUpdateDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
