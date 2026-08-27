using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        public List<MovieEntity> GetRange(HighlightType highlightType);
        public MovieEntity Get(int id);
        public void Add(MovieEntity movie);
        public void Update(MovieEntity movie);
        public void Delete(MovieEntity movie);
    }
}
