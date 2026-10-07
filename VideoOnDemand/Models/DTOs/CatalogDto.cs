using VideoOnDemand.Models.DTOs.Movie;
using VideoOnDemand.Models.DTOs.Series;
using VideoOnDemand.Models.Enums;

namespace VideoOnDemand.Models.DTOs
{
    public class CatalogDto
    {
        public List<MovieCatalogDto> MovieCatalogs { get; set; } = [];
        public List<SeriesCatalogDto> SeriesCatalogs { get; set; } = [];
    }
}
