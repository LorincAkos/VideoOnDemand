using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IMediaAssetRepository
    {
        public Task<MediaAssetEntity?> GetAsync(int id);
        public Task UpdateAsync();
    }
}
