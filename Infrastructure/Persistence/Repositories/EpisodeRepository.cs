using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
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

        public async Task UpdateDurationAsync(int id, int duration)
        {
            await context.Episodes
                .Where(e => e.Id == id)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(m => m.DurationInSeconds, duration));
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
