using Application.DTOs.MediaAsset;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IMediaAssetRepository
    {
        Task<MediaAssetEntity?> GetAsync(int id, CancellationToken ct);
        Task<List<MediaAssetEntity>> GetRangeAsync(CancellationToken ct);
        Task UpdateAsync(CancellationToken ct);
        Task<List<MediaAssetEntity>> GetWaitingTranscodesAsync(CancellationToken ct);
        Task<bool> TryMarkAsDeletingAsync(int id, CancellationToken ct);
        Task MarkDeletionFailedAsync(int id, CancellationToken ct);
        Task<bool> ExistsAsync(int id, CancellationToken ct);
    }
}
