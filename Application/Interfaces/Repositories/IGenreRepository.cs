using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IGenreRepository
    {
        public Task<GenreEntity?> GetAsync(int id);
        public Task<List<GenreEntity>> GetRangeAsync();
        public Task<List<GenreEntity>> GetByNameAsync(List<string> names);
        public Task AddAsync(GenreEntity entity);
        public Task SaveUpdateAsync();
        public Task<bool> DeleteAsync(int id);
    }
}
