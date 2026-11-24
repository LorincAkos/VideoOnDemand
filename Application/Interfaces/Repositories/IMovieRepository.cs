using Application.DTOs.Movie;
using Application.Models.QueryResults;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IMovieRepository
    {
        Task<FilteredMediaResult<MovieEntity>> GetRangeAsync(MovieSearchDto movieSearch, CancellationToken ct);
        Task<MovieEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<MovieEntity?> GetByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct);
        Task AddAsync(MovieEntity movie, CancellationToken ct);
        Task SaveUpdateAsync(CancellationToken ct);
        Task UpdateDurationAsync(int id, int duration, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
