using Application.DTOs.MediaAsset;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IMediaAssetRepository
    {
        public Task<MediaAssetEntity?> GetAsync(int id);
        public Task<List<MediaAssetEntity>> GetRangeAsync();
        public Task UpdateAsync();
        public Task<List<MediaAssetEntity>> GetWaitingTranscodesAsync();
        public Task<bool> TryMarkAsDeletingAsync(int id);
        public Task SetDeletingFalseAsync(int id);
    }
}
