using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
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
