using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        public Task<List<MovieEntity>> GetRangeAsync(HighlightType highlight);
        public Task<MovieEntity?> GetByIdAsync(int id);
        public Task AddAsync(MovieEntity movie);
        public Task SaveUpdateAsync();
        public Task<bool> DeleteAsync(int id);
    }
}
