using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class MovieRepository(AppDbContext context) : IMovieRepository
    {
        public async Task<List<MovieEntity>> GetRangeAsync(HighlightType highlightType)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Where(m => highlightType == HighlightType.None
                            || highlightType == HighlightType.All
                            || (m.TitleEntity.Highlight & highlightType) != 0)
                .ToListAsync();
        }

        public async Task<MovieEntity?> GetAsync(int id)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task UpdateAsync(MovieEntity entity)
        {
            context.Movies.Update(entity);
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
