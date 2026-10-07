using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class SeriesRepository(AppDbContext context) : ISeriesRepository
    {
        public async Task<List<SeriesEntity>> GetRangeAsync(HighlightType highlightType)
        {
            return await context.Series
                .Include(s => s.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(s => s.Seasons)
                  .ThenInclude(se => se.Episodes)
                .Where(s => highlightType == HighlightType.None
                            ? s.TitleEntity.Highlight == HighlightType.None
                            : (s.TitleEntity.Highlight & highlightType) != 0)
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

        public async Task UpdateAsync(SeriesEntity entity)
        {
            context.Series.Update(entity);
            await context.SaveChangesAsync();
        }
        public async Task DeleteAsync(SeriesEntity entity)
        {
            context.Series.Remove(entity);
            await context.SaveChangesAsync();
        }

        public async Task<bool> ExistAsync(int id)
        {
            return await context.Series.AnyAsync(s => s.Id == id);
        }
    }
}
