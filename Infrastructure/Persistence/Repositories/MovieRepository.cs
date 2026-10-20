using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class MovieRepository(AppDbContext context) : IMovieRepository
    {
        public async Task<List<MovieEntity>> GetRangeAsync(HighlightType highlight)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(m => m.MediaAsset)
                .Where(m => highlight.HasFlag(m.TitleEntity.Highlight))
                .ToListAsync();
        }

        public async Task<MovieEntity?> GetByIdAsync(int id)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(m => m.MediaAsset)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task SaveUpdateAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task AddAsync(MovieEntity entity)
        {
            context.Movies.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int affectedRows = await context.Titles
               .Where(t => t.Movie != null && t.Movie.Id == id)
               .ExecuteDeleteAsync();

            return affectedRows > 0;
        }

    }
}
