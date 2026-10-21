using Application.DTOs.MediaAsset;
using Application.Enums;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    internal class MediaAssetService(IMediaAssetRepository mediaAssetRepository, IMediaFileService mediaFileService) : IMediaAssetService
    {
        public async Task<List<MediaAssetListDto>> GetListAsync()
        {
            List<MediaAssetEntity> entities = await mediaAssetRepository.GetRangeAsync();

            return [.. entities.Select(m => new MediaAssetListDto
            {
                Id = m.Id,
                Type = m.MovieId is null ? TitleType.Series : TitleType.Movie,
                Status = m.Status,
                LogCount = m.TranscodeJobs.Count,
            }
            )];
        }

        public async Task<List<TranscodeQueueDto>> GetTranscodeQueueAsync()
        {
            return await mediaAssetRepository.GetQueueAsync();
        }

        public async Task<bool> DeleteFilesAsync(int mediaAssetId)
        {
            if (!await mediaAssetRepository.TryMarkAsDeletingAsync(mediaAssetId))
                return false;

            try
            {
                var mediaAsset = await mediaAssetRepository.GetAsync(mediaAssetId)
                    ?? throw new KeyNotFoundException();

                mediaFileService.DeleteAll(mediaAsset);

                mediaAsset.Status = MediaAssetStatus.NoFile;
                mediaAsset.IsDeleting = false;

                await mediaAssetRepository.UpdateAsync();

                return true;
            }
            catch
            {
                await mediaAssetRepository.SetDeletingFalseAsync(mediaAssetId);
                throw;
            }
        }
    }
}
