using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Services.Interfaces
{
    public interface IMovieService
    {
        public List<MovieCatalogDto> GetRange(MovieSearchDto movieSearchDto);
        public MovieDto? Get(int id);
        public void Add(MovieAddDto dto);
        public void Update(MovieUpdateDto dto);
        public void Delete(MovieCatalogDto dto);
    }
}
