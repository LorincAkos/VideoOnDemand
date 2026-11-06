using Application.DTOs.Genre;

namespace Application.Interfaces.Services
{
    public interface IGenreService
    {
        Task<List<GenreDto>> GetRangeAsync(CancellationToken ct);
        Task<GenreDto?> GetAsync(int id, CancellationToken ct);
        Task AddAsync(GenreEditDto dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, GenreEditDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
