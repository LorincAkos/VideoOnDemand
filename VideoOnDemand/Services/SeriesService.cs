using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class SeriesService(ISeriesRepository seriesRepository) : ISeriesService
    {
        public List<SeriesCatalogDto> GetRange()
        {
            List<SeriesEntity> entities = seriesRepository.GetRange();

            //TODO: mapping
            return [];
        }
        public SeriesDto? Get(int id)
        {
            SeriesEntity? entity = seriesRepository.Get(id);

            if (entity != null)
            {
                return new SeriesDto
                {
                    Id = entity.Id,
                    Title = entity.TitleEntity.Title,
                    Description = entity.TitleEntity.Description,
                    ImageUrl = entity.TitleEntity.ImgUrl,
                    Release = entity.TitleEntity.Release,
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
                            DurationInSecond = e.DurationInSecond,
                        })],
                    })],
                };
            }
            return null;
        }

        public void Add(SeriesAddDto dto)
        {

        }

        public void Update(SeriesUpdateDto dto)
        {
            throw new NotImplementedException();
        }
        public void Delete(SeriesCatalogDto entity)
        {
            throw new NotImplementedException();
        }
    }
}
