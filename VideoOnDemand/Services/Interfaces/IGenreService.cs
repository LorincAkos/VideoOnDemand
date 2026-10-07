using VideoOnDemand.Models.DTOs;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IGenreService
    {
        public Task<List<GenreDto>> GetRangeAsync();
        public Task AddAsync(GenreDto dto);
    }
}
