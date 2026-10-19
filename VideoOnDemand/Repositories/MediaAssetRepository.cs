using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class MediaAssetRepository(AppDbContext context) : IMediaAssetRepository
    {
        public async Task<MediaAssetEntity?> GetAsync(int id)
        {
            return await context.MediaAssets.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task UpdateAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
