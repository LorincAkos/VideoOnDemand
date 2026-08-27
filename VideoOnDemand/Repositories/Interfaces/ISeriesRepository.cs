using VideoOnDemand.Models.Entities;

namespace VideoOnDemand.Repositories.Interfaces
{
    public interface ISeriesRepository
    {
        public List<SeriesEntity> GetRange();
        public SeriesEntity? Get(int id);
        public void Add(SeriesEntity entity);
        public void Update(SeriesEntity entity);
        public void Delete(SeriesEntity entity);
    }
}
