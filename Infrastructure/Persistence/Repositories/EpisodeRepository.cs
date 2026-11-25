using Application.Enums;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class EpisodeRepository(AppDbContext context) : IEpisodeRepository
    {
        public async Task<EpisodeEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await context.Episodes
                .Include(e => e.MediaAsset)
                .Where(e => e.Id == id)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<List<EpisodeEntity>> GetRangeBySeasonIdAsync(int seasonId, CancellationToken ct)
        {
            return await context.Episodes
                .Where(e => e.SeasonId == seasonId)
                .ToListAsync(ct);
        }

        public async Task AddAsync(EpisodeEntity entity, CancellationToken ct)
        {
            context.Episodes.Add(entity);
            await context.SaveChangesAsync(ct);
        }

        public async Task SaveUpdateAsync(CancellationToken ct)
        {
            await context.SaveChangesAsync(ct);
        }

        public async Task UpdateDurationAsync(int id, int duration, CancellationToken ct)
        {
            await context.Episodes
                .Where(e => e.Id == id)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(m => m.DurationInSeconds, duration), ct);
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            int affectedRows = await context.Episodes
               .Where(e => e.Id == id)
               .ExecuteDeleteAsync(ct);

            return affectedRows > 0;
        }
    }
}
