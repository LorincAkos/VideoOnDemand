using Application.DTOs.Genre;

namespace Application.Interfaces.Services
{
    public interface IGenreService
    {
        public Task<List<GenreDto>> GetRangeAsync();
        public Task<GenreDto?> GetAsync(int id);
        public Task AddAsync(GenreEditDto dto);
        public Task<bool> UpdateAsync(int id, GenreEditDto dto);
        public Task<bool> DeleteAsync(int id);
    }
}
