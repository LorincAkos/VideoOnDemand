using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class MovieService(IMovieRepository movieRepository) : IMovieService
    {
        public List<MovieCatalogDto> GetRange(MovieSearchDto movieSearchDto)
        {
            List<MovieEntity> entities = movieRepository.GetRange(movieSearchDto.Highlight);

            //TODO: mapping
            return [];
        }
        public MovieDto? Get(int id)
        {
            MovieEntity? entity = movieRepository.Get(id);
            if (entity != null)
            {
                return new MovieDto
                {
                    Id = entity.Id,
                    Title = entity.TitleEntity.Title,
                    Description = entity.TitleEntity.Description,
                    ImageUrl = entity.TitleEntity.ImgUrl,
                    Release = entity.TitleEntity.Release,
                    Highlight = entity.TitleEntity.Highlight,
                    Genres = [.. entity.TitleEntity.Genres.Select(g => g.Name)],
                    DurationInSecond = entity.DurationInSeconds
                };
            }
            return null;
        }
        public void Add(MovieAddDto dto)
        {
            throw new NotImplementedException();
        }
        public void Update(MovieUpdateDto dto)
        {
            throw new NotImplementedException();
        }
        public void Delete(MovieCatalogDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
