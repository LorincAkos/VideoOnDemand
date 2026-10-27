using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;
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
                Title = GetTitle(m),
                Type = m.MovieId is null ? TitleType.Series : TitleType.Movie,
                Status = m.Status,
                LogCount = m.TranscodeJobs.Count,
            }
            )];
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

        private static string GetTitle(MediaAssetEntity entity)
        {
            return entity.Movie == null ?
                entity.Episode == null ? "Title fetch error"
                : entity.Episode.Season.Series.TitleEntity.Title + "/S" + entity.Episode.Season.SeasonNumber + "/E" + entity.Episode.EpisodeNumber
                : entity.Movie.TitleEntity.Title;
        }
    }
}
