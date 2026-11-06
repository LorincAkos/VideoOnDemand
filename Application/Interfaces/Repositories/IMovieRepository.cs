using Application.DTOs.Movie;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Repositories
{
    public interface IMovieRepository
    {
        Task<List<MovieEntity>> GetRangeAsync(MovieSearchDto movieSearch, CancellationToken ct);
        Task<MovieEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(MovieEntity movie, CancellationToken ct);
        Task SaveUpdateAsync(CancellationToken ct);
        Task UpdateDurationAsync(int id, int duration, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
