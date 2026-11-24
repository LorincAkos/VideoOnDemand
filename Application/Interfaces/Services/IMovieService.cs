using Application.DTOs.Catalog;
using Application.DTOs.Movie;
using Application.DTOs.Page;

namespace Application.Interfaces.Services
{
    public interface IMovieService
    {
        Task<MovieDto?> GetAsync(int id, CancellationToken ct);
        Task<MovieDto?> GetByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct);
        Task<PagedResultDto<CatalogDto>> GetRangeAsync(MovieSearchDto movieSearch, CancellationToken ct);
        Task<List<MovieListDto>> GetListAsync(MovieSearchDto movieSearch, CancellationToken ct);
        Task AddAsync(MovieAddDto dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, MovieUpdateDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
