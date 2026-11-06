using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IGenreRepository
    {
        Task<GenreEntity?> GetAsync(int id, CancellationToken ct);
        Task<List<GenreEntity>> GetRangeAsync(CancellationToken ct);
        Task<List<GenreEntity>> GetByNameAsync(List<string> names, CancellationToken ct);
        Task AddAsync(GenreEntity entity, CancellationToken ct);
        Task SaveUpdateAsync(CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
