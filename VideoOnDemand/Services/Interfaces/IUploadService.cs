using VideoOnDemand.Models.DTOs.Upload;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IUploadService
    {
        public Task<UploadSessionDto> CreateAsync(
        CreateUploadDto dto,
        CancellationToken cancellationToken);

        public Task<UploadSessionDto?> GetAsync(
            int uploadId,
            CancellationToken cancellationToken);

        public Task UploadChunkAsync(
            int uploadId,
            int index,
            Stream content,
            CancellationToken cancellationToken);

        public Task<int> CompleteAsync(
            int uploadId,
            CancellationToken cancellationToken);
    }
}
