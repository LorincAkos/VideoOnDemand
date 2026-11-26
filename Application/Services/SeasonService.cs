using Application.DTOs.Episode;
using Application.DTOs.Season;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class SeasonService(
        ISeasonRepository seasonRepository,
        ISeriesRepository seriesRepository,
        IMediaAssetRepository mediaAssetRepository,
        IMediaFileService mediaFileService) : ISeasonService
    {

        public async Task<SeasonDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            SeasonEntity? entity = await seasonRepository.GetByIdAsync(id, ct);

            if (entity is not null)
            {
                return new()
                {
                    Id = entity.Id,
                    Title = entity.Title,
                    Description = entity.Description,
                    SeasonNumber = entity.SeasonNumber,

                    Episodes = [.. entity.Episodes.Select(e => new EpisodeDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        EpisodeNumber = e.EpisodeNumber,
                        Description = e.Description,
                        DurationInSeconds = e.DurationInSeconds,
                        MediaAssetId = e.MediaAsset.Id,
                        MediaAssetStatus = e.MediaAsset.Status,
                    })],

                };
            }
            return null;


        }

        public async Task<List<SeasonDto>> GetRangeBySeriesIdAsync(int seriesId, CancellationToken ct)
        {
            List<SeasonEntity> entities = await seasonRepository.GetRangeBySeriesIdAsync(seriesId, ct);

            return [.. entities.Select(s => new SeasonDto
            {
                Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    SeasonNumber = s.SeasonNumber,

                    Episodes = [.. s.Episodes.Select(e => new EpisodeDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        EpisodeNumber = e.EpisodeNumber,
                        Description = e.Description,
                        DurationInSeconds = e.DurationInSeconds
                    })],
            })];
        }
        public async Task<bool> AddAsync(int seriesId, SeasonAddDto dto, CancellationToken ct)
        {
            if (!await seriesRepository.ExistAsync(seriesId, ct))
            {
                return false;
            }

            SeasonEntity entity = new()
            {
                SeriesId = seriesId,
                Title = dto.Title,
                Description = dto.Description,
                SeasonNumber = dto.SeasonNumber,

                Episodes = [.. dto.Episodes.Select(e => new EpisodeEntity
                {
                    Title = e.Title,
                    Description= e.Description,
                    EpisodeNumber= e.EpisodeNumber,
                    MediaAsset = new(),
                })],
            };

            await seasonRepository.AddAsync(entity, ct);
            return true;
        }
        public async Task<bool> UpdateAsync(int id, SeasonUpdateDto dto, CancellationToken ct)
        {
            SeasonEntity? entity = await seasonRepository.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return false;
            }

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.SeasonNumber = dto.SeasonNumber;

            await seasonRepository.SaveUpdateAsync(ct);
            return true;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            SeasonEntity entity = await seasonRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException();

            List<MediaAssetEntity> mediaAssets = [.. entity.Episodes
                .Where(episode => episode.MediaAsset is not null)
                .Select(episode => episode.MediaAsset)];

            List<int> mediaAssetIds = [.. mediaAssets.Select(asset => asset.Id)];

            if (!await mediaAssetRepository.TryMarkAsDeletingAsync(mediaAssetIds, ct))
            {
                return false;
            }

            try
            {
                foreach (MediaAssetEntity mediaAsset in mediaAssets)
                {
                    mediaFileService.DeleteAll(mediaAsset);
                }

                if (!await seasonRepository.DeleteAsync(id, ct))
                {
                    throw new InvalidOperationException(
                        $"Failed to delete season {id}.");
                }

                mediaFileService.DeleteSeasonFolder(entity);
                return true;
            }
            catch
            {
                foreach (int mediaAssetId in mediaAssetIds)
                {
                    await mediaAssetRepository.MarkDeletionFailedAsync(
                        mediaAssetId, CancellationToken.None);
                }

                throw;
            }
        }
    }
}
