using Domain.Entities;
using Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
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
