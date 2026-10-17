using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Genre;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IGenreService
    {
        public Task<List<GenreDto>> GetRangeAsync();
        public Task AddAsync(GenreEditDto dto);
        public Task<bool> UpdateAsync(int id, GenreEditDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
