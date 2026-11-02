using Application.DTOs.Catalog;
using Application.DTOs.Movie;
using Application.DTOs.Page;

namespace Application.Interfaces.Services
{
    public interface IMovieService
    {
        public Task<MovieDto?> GetAsync(int id);
        public Task<PagedResultDto<CatalogDto>> GetRangeAsync(MovieSearchDto movieSearchDto);
        public Task<List<MovieListDto>> GetListAsync(MovieSearchDto movieSearch);
        public Task AddAsync(MovieAddDto dto);
        public Task<bool> UpdateAsync(int id, MovieUpdateDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
