using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class GenreRepository(AppDbContext context) : IGenreRepository
    {
        public async Task<GenreEntity?> GetAsync(int id)
        {
            return await context.Genres
                .FirstOrDefaultAsync(g => g.Id == id);
        }
        public async Task<List<GenreEntity>> GetRangeAsync()
        {
            return await context.Genres.ToListAsync();
        }

        public async Task<List<GenreEntity>> GetByNameAsync(List<string> names)
        {
            return await context.Genres
                .Where(g => names.Contains(g.Name))
                .ToListAsync();
        }

        public async Task AddAsync(GenreEntity entity)
        {
            context.Genres.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task SaveUpdateAsync()
        {
            await context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            int affectedRows = await context.Genres
               .Where(g => g.Id == id)
               .ExecuteDeleteAsync();

            return affectedRows > 0;
        }
    }
}
