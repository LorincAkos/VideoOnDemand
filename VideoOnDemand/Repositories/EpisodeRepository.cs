using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class EpisodeRepository(AppDbContext context) : IEpisodeRepository
    {
        public async Task<EpisodeEntity?> GetByIdAsync(int id)
        {
            return await context.Episodes
                .Where(e => e.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<EpisodeEntity>> GetRangeBySeasonIdAsync(int seasonId)
        {
            return await context.Episodes
                .Where(e => e.SeasonId == seasonId)
                .ToListAsync();
        }

        public async Task AddAsync(EpisodeEntity entity)
        {
            context.Episodes.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task SaveUpdateAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int affectedRows = await context.Episodes
               .Where(e => e.Id == id)
               .ExecuteDeleteAsync();

            return affectedRows > 0;
        }
    }
}
