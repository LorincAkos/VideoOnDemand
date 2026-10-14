using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.DTOs.Episode;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IGenreService
    {
        public Task<List<GenreDto>> GetRangeAsync();
        public Task AddAsync(GenreDto dto);
        public Task<bool> UpdateAsync(int id, GenreDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
