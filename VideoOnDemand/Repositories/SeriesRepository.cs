using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.DTOs.Series;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class SeriesRepository(AppDbContext context) : ISeriesRepository
    {
        public async Task<List<SeriesEntity>> GetRangeAsync(HighlightType highlight, string[]? genreNames)
        {
            return await context.Series
                .Include(s => s.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(s => s.Seasons)
                  .ThenInclude(se => se.Episodes)
                .Where(s => highlight.HasFlag(s.TitleEntity.Highlight))
                .ToListAsync();


        }

        public async Task<SeriesEntity?> GetAsync(int id)
        {
            return await context.Series
                .Include(s => s.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(s => s.Seasons)
                  .ThenInclude(se => se.Episodes)
                      .ThenInclude(ep => ep.MediaAsset)
                .FirstOrDefaultAsync(s => s.Id.Equals(id));
        }

        public async Task AddAsync(SeriesEntity entity)
        {
            context.Series.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task SaveUpdateAsync()
        {
            await context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            int affectedRows = await context.Titles
               .Where(t => t.Movie != null && t.Movie.Id == id)
               .ExecuteDeleteAsync();

            return affectedRows > 0;
        }

        public async Task<bool> ExistAsync(int id)
        {
            return await context.Series.AnyAsync(s => s.Id == id);
        }
    }
}
