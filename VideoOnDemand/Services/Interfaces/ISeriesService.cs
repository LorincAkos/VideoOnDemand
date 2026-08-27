using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Services.Interfaces
{
    public interface ISeriesService
    {
        public List<SeriesCatalogDto> GetRange();
        public SeriesDto? Get(int id);
        public void Add(SeriesAddDto dto);
        public void Update(SeriesUpdateDto dto);
        public void Delete(SeriesCatalogDto entity);
    }
}
