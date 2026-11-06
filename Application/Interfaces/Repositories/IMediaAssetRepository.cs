using Application.DTOs.MediaAsset;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IMediaAssetRepository
    {
        public Task<MediaAssetEntity?> GetAsync(int id, CancellationToken ct);
        public Task<List<MediaAssetEntity>> GetRangeAsync(CancellationToken ct);
        public Task UpdateAsync(CancellationToken ct);
        public Task<List<MediaAssetEntity>> GetWaitingTranscodesAsync(CancellationToken ct);
        public Task<bool> TryMarkAsDeletingAsync(int id, CancellationToken ct);
        public Task SetDeletingFalseAsync(int id, CancellationToken ct);
    }
}
