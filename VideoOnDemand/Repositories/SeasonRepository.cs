using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class SeasonRepository(AppDbContext context) : ISeasonRepository
    {

        public Task<SeasonEntity?> GetByIdAsync(int id)
        {
            return context.Seasons
                .Include(s => s.Episodes)   
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync();
        }
        public Task<List<SeasonEntity>> GetRangeBySeriesIdAsync(int seriesId)
        {
            return context.Seasons
                .Include(s => s.Episodes)
                .Where(s => s.SeriesId == seriesId)
                .ToListAsync();
        }
        public async Task AddAsync(SeasonEntity entity)
        {
            context.Seasons.Add(entity);
            await context.SaveChangesAsync();
        }
        public async Task SaveUpdateAsync()
        {
            await context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            int affectedRows = await context.Seasons
               .Where(s => s.Id == id)
               .ExecuteDeleteAsync();

            return affectedRows > 0;
        }
        public async Task<bool> ExistAsync(int id)
        {
            return await context.Seasons.AnyAsync(s => s.Id == id);
        }

    }
}
