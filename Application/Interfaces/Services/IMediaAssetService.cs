using Application.DTOs.MediaAsset;

namespace Application.Interfaces.Services
{
    public interface IMediaAssetService
    {
        public Task<List<MediaAssetListDto>> GetListAsync();
        public Task<List<TranscodeQueueDto>> GetTranscodeQueueAsync();
        public Task<bool> DeleteFilesAsync(int mediaAssetId);
    }
}
