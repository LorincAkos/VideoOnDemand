using VideoOnDemand.Models.DTOs;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IVideoService
    {
        HlsFileResult GetHlsFile(int mediaAssetId, string? path, CancellationToken ct);
    }
}
