using Application.DTOs.Movie;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IMovieRepository
    {
        public Task<List<MovieEntity>> GetRangeAsync(MovieSearchDto search);
        public Task<MovieEntity?> GetByIdAsync(int id);
        public Task AddAsync(MovieEntity movie);
        public Task SaveUpdateAsync();
        public Task UpdateDurationAsync(int id, int duration);
        public Task<bool> DeleteAsync(int id);
    }
}
