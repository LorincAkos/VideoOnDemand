using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IMediaAssetRepository
    {
        public Task<MediaAssetEntity?> GetAsync(int id);
        public Task UpdateAsync();
    }
}
