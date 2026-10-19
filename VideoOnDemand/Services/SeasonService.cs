using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class SeasonService(ISeasonRepository seasonRepository,ISeriesRepository seriesRepository) : ISeasonService
    {

        public async Task<SeasonDto?> GetByIdAsync(int id)
        {
            SeasonEntity? entity = await seasonRepository.GetByIdAsync(id);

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
                        DurationInSeconds = e.DurationInSeconds
                    })],

                };
            }
            return null;


        }

        public async Task<List<SeasonDto>> GetRangeBySeriesIdAsync(int seriesId)
        {
            List<SeasonEntity> entities = await seasonRepository.GetRangeBySeriesIdAsync(seriesId);
            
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
        public async Task<bool> AddAsync(int seriesId ,SeasonAddDto dto)
        {
            if (!await seriesRepository.ExistAsync(seriesId))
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
                    DurationInSeconds = e.DurationInSeconds,
                    MediaAsset = new(),
                })],
            };

            await seasonRepository.AddAsync(entity);
            return true;
        }
        public async Task<bool> UpdateAsync(int id, SeasonUpdateDto dto)
        {
            SeasonEntity? entity = await seasonRepository.GetByIdAsync(id);

            if (entity is null)
            {
                return false;
            }

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.SeasonNumber = dto.SeasonNumber;

            await seasonRepository.SaveUpdateAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await seasonRepository.DeleteAsync(id);
        }
    }
}
