using Application.DTOs.MediaAsset;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class MediaAssetService(
        IMediaAssetRepository mediaAssetRepository,
        IMediaFileService mediaFileService,
        IUploadRepository uploadRepository,
        ITranscodeJobRepository transcodeJobRepository) : Interfaces.Services.IMediaAssetService
    {
        public async Task<List<MediaAssetListDto>> GetListAsync(CancellationToken ct)
        {
            List<MediaAssetEntity> entities = await mediaAssetRepository.GetRangeAsync(ct);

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

        public async Task<bool> DeleteFilesAsync(int mediaAssetId, CancellationToken ct)
        {
            if (!await mediaAssetRepository.TryMarkAsDeletingAsync([mediaAssetId], ct))
                return false;

            try
            {
                MediaAssetEntity mediaAsset = await mediaAssetRepository.GetAsync(mediaAssetId, ct)
                    ?? throw new KeyNotFoundException();

                mediaFileService.DeleteAll(mediaAsset);

                mediaAsset.Status = MediaAssetStatus.NoFile;
                mediaAsset.IsDeleting = false;

                mediaAsset.Movie?.DurationInSeconds = null;
                mediaAsset.Episode?.DurationInSeconds = null;

                await uploadRepository.RemoveByMediaAssetIdAsync(mediaAssetId, ct);
                await transcodeJobRepository.RemoveByMediaAssetIdAsync(mediaAssetId, ct);

                await mediaAssetRepository.UpdateAsync(ct);

                return true;
            }
            catch
            {
                await mediaAssetRepository.MarkDeletionFailedAsync(mediaAssetId, CancellationToken.None);
                throw;
            }
        }

        private static string GetTitle(MediaAssetEntity entity)
        {
            return entity.Movie == null
                ? entity.Episode == null
                ? "Title fetch error"
                : entity.Episode.Season.Series.TitleEntity.Title + "/S" + entity.Episode.Season.SeasonNumber + "/E" + entity.Episode.EpisodeNumber
                : entity.Movie.TitleEntity.Title;
        }
    }
}
