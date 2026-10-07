using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        public Task<List<MovieEntity>> GetRangeAsync(HighlightType highlightType);
        public Task<MovieEntity?> GetAsync(int id);
        public Task AddAsync(MovieEntity movie);
        public Task UpdateAsync(MovieEntity movie);
        public Task DeleteAsync(MovieEntity movie);
    }
}
