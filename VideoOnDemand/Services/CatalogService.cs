using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class CatalogService(IMovieRepository movieRepository, ISeriesRepository seriesRepository) : ICatalogService
    {
        public List<CatalogDto> GetRange()
        {
            //List<MovieEntity> movies = movieRepository.GetRange();
            //List<SeriesEntity> series = seriesRepository.GetRange();

            //TODO: mapping
            return [];
        }
    }
}
