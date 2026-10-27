using Application.DTOs.MediaAsset;
using Application.Enums;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class MediaAssetRepository(AppDbContext context) : IMediaAssetRepository
    {
        public async Task<MediaAssetEntity?> GetAsync(int id)
        {
            return await context.MediaAssets
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<MediaAssetEntity>> GetRangeAsync()
        {
            return await context.MediaAssets
                .Include(m => m.TranscodeJobs)
                .Include(m => m.Movie)
                .ThenInclude(m => m.TitleEntity)
                .Include(m => m.Episode)
                    .ThenInclude(e => e.Season)
                    .ThenInclude(s => s.Series)
                    .ThenInclude(s => s.TitleEntity)
                .ToListAsync();
        }

        public async Task<List<MediaAssetEntity>> GetWaitingTranscodesAsync()
        {
            return await context.MediaAssets
                .AsNoTracking()
                .Where(m =>
                    m.Status == MediaAssetStatus.Uploaded &&
                    !context.TranscodeJobs.Any(j =>
                        j.MediaAssetId == m.Id &&
                        (j.Status == TranscodeStatus.Pending ||
                         j.Status == TranscodeStatus.Processing)))
                .Include(m => m.Movie)
                    .ThenInclude(m => m.TitleEntity)
                .Include(m => m.Episode)
                    .ThenInclude(e => e.Season)
                    .ThenInclude(sea => sea.Series)
                    .ThenInclude(s => s.TitleEntity)
                .ToListAsync();
        }
        public async Task UpdateAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task<bool> TryMarkAsDeletingAsync(int id)
        {
            return await context.MediaAssets
                .Where(m => m.Id == id &&
                    !m.IsDeleting &&
                    m.Status != MediaAssetStatus.Processing)
                .Where(m => !context.TranscodeJobs.Any(j =>
                    j.MediaAssetId == m.Id &&
                    (j.Status == TranscodeStatus.Pending ||
                     j.Status == TranscodeStatus.Processing)))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(m => m.IsDeleting, true)) == 1;
        }

        public async Task SetDeletingFalseAsync(int id)
        {
            await context.MediaAssets
                .Where(m => m.Id == id && m.IsDeleting)
                .ExecuteUpdateAsync(setters => setters.SetProperty(m => m.IsDeleting, false));
        }
    }
}
