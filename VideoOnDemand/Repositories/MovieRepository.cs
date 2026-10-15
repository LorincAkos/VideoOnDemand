using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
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
