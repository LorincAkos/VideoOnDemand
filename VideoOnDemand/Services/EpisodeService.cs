using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class EpisodeService(IEpisodeRepository episodeRepository, ISeasonRepository seasonRepository) : IEpisodeService
    {
        public async Task<EpisodeDto?> GetByIdAsync(int id)
        {
            EpisodeEntity? entity = await episodeRepository.GetByIdAsync(id);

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
        public async Task<List<EpisodeDto>> GetRangeBySeasonIdAsync(int seasonId)
        {
            List<EpisodeEntity> entities = await episodeRepository.GetRangeBySeasonIdAsync(seasonId);

            return [.. entities.Select(e => new EpisodeDto
            {
                Id = e.Id,
                Title = e.Title,
                EpisodeNumber = e.EpisodeNumber,
                Description = e.Description,
                DurationInSeconds = e.DurationInSeconds,
            })];
        }
        public async Task<bool> AddAsync(int seasonId, EpisodeAddDto dto)
        {
            if (!await seasonRepository.ExistAsync(seasonId))
            {
                return false;
            }

            EpisodeEntity entity = new()
            {
                SeasonId = seasonId,
                Title = dto.Title,
                EpisodeNumber = dto.EpisodeNumber,
                Description = dto.Description,
                DurationInSeconds = dto.DurationInSeconds,
                MediaAsset = new()
            };

            await episodeRepository.AddAsync(entity);
            return true;
        }

        public async Task<bool> UpdateAsync(int id, EpisodeUpdateDto dto)
        {
            EpisodeEntity? entity = await episodeRepository.GetByIdAsync(id);

            if (entity is null)
            {
                return false;
            }

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.EpisodeNumber = dto.EpisodeNumber;
            entity.DurationInSeconds = dto.DurationInSeconds;

            await episodeRepository.SaveUpdateAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await seasonRepository.DeleteAsync(id);
        }
    }
}
