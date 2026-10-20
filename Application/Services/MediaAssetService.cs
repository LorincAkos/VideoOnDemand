using Application.DTOs.MediaAsset;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    internal class MediaAssetService(IMediaAssetRepository mediaAssetRepository) : IMediaAssetService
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
    }
}
