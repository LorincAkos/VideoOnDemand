using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Models.DTOs.Series;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class SeriesService(ISeriesRepository seriesRepository, IGenreRepository genreRepository) : ISeriesService
    {
        public async Task<List<SeriesDto>> GetRangeAsync(HighlightType highlightType)
        {
            List<SeriesEntity> entities = await seriesRepository.GetRangeAsync(highlightType);

            return [.. entities.Select(s => new SeriesDto
            {
                Id = s.Id,
                Title = s.TitleEntity.Title,
                Description = s.TitleEntity.Description,
                ImageUrl = s.TitleEntity.ImageUrl,
                Release = s.TitleEntity.ReleaseDate,
                HighLightType = s.TitleEntity.Highlight,
                Genres = [.. s.TitleEntity.Genres.Select(g => g.Name)],
                Seasons = [.. s.Seasons.Select(se => new SeasonDto {
                        Id = se.Id,
                        Title = se.Title,
                        Description = se.Description,
                        SeasonNumber = se.SeasonNumber,
                        Episodes = [.. se.Episodes.Select(e => new EpisodeDto {
                            Id =e.Id,
                            Title = e.Title,
                            Description =e.Description,
                            DurationInSeconds = e.DurationInSeconds,
                        })],
                    })],
            })];

        }
        public async Task<SeriesDto?> GetAsync(int id)
        {
            SeriesEntity? entity = await seriesRepository.GetAsync(id);

            if (entity != null)
            {
                return new SeriesDto
                {
                    Id = entity.Id,
                    Title = entity.TitleEntity.Title,
                    Description = entity.TitleEntity.Description,
                    ImageUrl = entity.TitleEntity.ImageUrl,
                    Release = entity.TitleEntity.ReleaseDate,
                    HighLightType = entity.TitleEntity.Highlight,
                    Genres = [.. entity.TitleEntity.Genres.Select(g => g.Name)],
                    Seasons = [.. entity.Seasons.Select(se => new SeasonDto {
                        Id = se.Id,
                        Title = se.Title,
                        Description = se.Description,
                        SeasonNumber = se.SeasonNumber,
                        Episodes = [.. se.Episodes.Select(e => new EpisodeDto {
                            Id =e.Id,
                            Title = e.Title,
                            Description =e.Description,
                            DurationInSeconds = e.DurationInSeconds,
                        })],
                    })],
                };
            }
            return null;
        }
        public async Task AddAsync(SeriesAddDto dto)
        {
            SeriesEntity entity = new()
            {
                TitleEntity = new()
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    ImageUrl = dto.ImageUrl,
                    ReleaseDate = dto.ReleaseDate,
                    Type = TitleType.Movie,
                    Highlight = dto.Highlight,
                    Genres = await genreRepository.GetByNameAsync(dto.GenreNames),
                },
                Seasons = [.. dto.Seasons.Select(s => new SeasonEntity
                {
                    Title = s.Title,
                    Description=s.Description,
                    SeasonNumber=s.SeasonNumber,

                    Episodes= [.. s.Episodes.Select(e => new EpisodeEntity 
                    {
                        Title=e.Title,
                        Description = e.Description,
                        EpisodeNumber=e.EpisodeNumber,
                        DurationInSeconds = e.DurationInSeconds
                    })],
                })],
            };

            await seriesRepository.AddAsync(entity);
        }
        public async Task UpdateAsync(SeriesUpdateDto dto)
        {
            throw new NotImplementedException();
        }
        public async Task DeleteAsync(SeriesCatalogDto entity)
        {
            throw new NotImplementedException();
        }
    }
}
