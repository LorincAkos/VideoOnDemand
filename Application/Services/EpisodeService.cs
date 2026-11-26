using Domain.Entities;
using Application.DTOs.Episode;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class EpisodeService(
        IEpisodeRepository episodeRepository,
        ISeasonRepository seasonRepository,
        IMediaFileService mediaFileService,
        IMediaAssetRepository mediaAssetRepository) : IEpisodeService
    {
        public async Task<EpisodeDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            EpisodeEntity? entity = await episodeRepository.GetByIdAsync(id, ct);

            if (entity is not null)
            {
                return new()
                {
                    Id = entity.Id,
                    Title = entity.Title,
                    EpisodeNumber = entity.EpisodeNumber,
                    Description = entity.Description,
                    DurationInSeconds = entity.DurationInSeconds,
                };
            }

            return null;
        }
        public async Task<List<EpisodeDto>> GetRangeBySeasonIdAsync(int seasonId, CancellationToken ct)
        {
            List<EpisodeEntity> entities = await episodeRepository.GetRangeBySeasonIdAsync(seasonId, ct);

            return [.. entities.Select(e => new EpisodeDto
            {
                Id = e.Id,
                Title = e.Title,
                EpisodeNumber = e.EpisodeNumber,
                Description = e.Description,
                DurationInSeconds = e.DurationInSeconds,
            })];
        }
        public async Task<bool> AddAsync(int seasonId, EpisodeAddDto dto, CancellationToken ct)
        {
            if (!await seasonRepository.ExistAsync(seasonId, ct))
            {
                return false;
            }

            EpisodeEntity entity = new()
            {
                SeasonId = seasonId,
                Title = dto.Title,
                EpisodeNumber = dto.EpisodeNumber,
                Description = dto.Description,
                MediaAsset = new()
            };

            await episodeRepository.AddAsync(entity, ct);
            return true;
        }

        public async Task<bool> UpdateAsync(int id, EpisodeUpdateDto dto, CancellationToken ct)
        {
            EpisodeEntity? entity = await episodeRepository.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return false;
            }

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.EpisodeNumber = dto.EpisodeNumber;

            await episodeRepository.SaveUpdateAsync(ct);
            return true;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            EpisodeEntity entity = await episodeRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException();

            if (entity.MediaAsset is not null)
            {
                if (!await mediaAssetRepository.TryMarkAsDeletingAsync([entity.MediaAsset.Id], ct))
                {
                    return false;
                }

                try
                {
                    mediaFileService.DeleteAll(entity.MediaAsset);

                    return await episodeRepository.DeleteAsync(entity.Id, ct);

                }
                catch
                {
                    await mediaAssetRepository.MarkDeletionFailedAsync(entity.MediaAsset.Id, CancellationToken.None);
                    throw;
                }
            }

            return await episodeRepository.DeleteAsync(id, ct);
        }
    }
}
