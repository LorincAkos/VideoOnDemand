using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class SeasonRepository(AppDbContext context) : ISeasonRepository
    {

        public Task<SeasonEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return context.Seasons
                .Include(s => s.Episodes)
                    .ThenInclude(e => e.MediaAsset)
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync(ct);
        }
        public Task<List<SeasonEntity>> GetRangeBySeriesIdAsync(int seriesId, CancellationToken ct)
        {
            return context.Seasons
                .Include(s => s.Episodes)
                .Where(s => s.SeriesId == seriesId)
                .ToListAsync(ct);
        }
        public async Task AddAsync(SeasonEntity entity, CancellationToken ct)
        {
            context.Seasons.Add(entity);
            await context.SaveChangesAsync(ct);
        }
        public async Task SaveUpdateAsync(CancellationToken ct)
        {
            await context.SaveChangesAsync(ct);
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            int affectedRows = await context.Seasons
               .Where(s => s.Id == id)
               .ExecuteDeleteAsync(ct);

            return affectedRows > 0;
        }
        public async Task<bool> ExistAsync(int id, CancellationToken ct)
        {
            return await context.Seasons.AnyAsync(s => s.Id == id, ct);
        }

    }
}
