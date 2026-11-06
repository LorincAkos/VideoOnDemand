using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class GenreRepository(AppDbContext context) : IGenreRepository
    {
        public async Task<GenreEntity?> GetAsync(int id, CancellationToken ct)
        {
            return await context.Genres
                .FirstOrDefaultAsync(g => g.Id == id, ct);
        }
        public async Task<List<GenreEntity>> GetRangeAsync(CancellationToken ct)
        {
            return await context.Genres.ToListAsync(ct);
        }

        public async Task<List<GenreEntity>> GetByNameAsync(List<string> names, CancellationToken ct)
        {
            return await context.Genres
                .Where(g => names.Contains(g.Name))
                .ToListAsync(ct);
        }

        public async Task AddAsync(GenreEntity entity, CancellationToken ct)
        {
            context.Genres.Add(entity);
            await context.SaveChangesAsync(ct);
        }

        public async Task SaveUpdateAsync(CancellationToken ct)
        {
            await context.SaveChangesAsync(ct);
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            int affectedRows = await context.Genres
               .Where(g => g.Id == id)
               .ExecuteDeleteAsync(ct);

            return affectedRows > 0;
        }
    }
}
