using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IGenreRepository
    {
        public Task<List<GenreEntity>> GetRangeAsync();
        public Task<List<GenreEntity>> GetByNameAsync(List<string> names);
        public Task AddAsync(GenreEntity entity);
    }
}
