using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IVideoService
    {
        HlsFileResult GetHlsFile(string videoId, string? path);
    }
}
