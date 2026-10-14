using VideoOnDemand.Models.DTOs.Movie;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IMovieService
    {
        public Task<List<MovieDto>> GetRangeAsync(MovieSearchDto movieSearchDto);
        public Task<MovieDto?> GetAsync(int id);
        public Task AddAsync(MovieAddDto dto);
        public Task<bool> UpdateAsync(int id, MovieUpdateDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
