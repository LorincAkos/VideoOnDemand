using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class SeriesRepository(AppDbContext context) : ISeriesRepository
    {
        public List<SeriesEntity> GetRange()
        {
            return [
                .. context.Series
                .Include(s => s.TitleEntity)
                ];
        }

        public SeriesEntity? Get(int id)
        {
            return context.Series
                .Include(s => s.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(s => s.Seasons)
                  .ThenInclude(se => se.Episodes)
                      .ThenInclude(ep => ep.MediaAsset)
                .FirstOrDefault(s => s.Id.Equals(id));
        }

        public void Add(SeriesEntity entity)
        {
            context.Series.Add(entity);
            context.SaveChanges();
        }

        public void Update(SeriesEntity entity)
        {
            context.Series.Update(entity);
            context.SaveChanges();
        }
        public void Delete(SeriesEntity entity)
        {
            context.Series.Remove(entity);
            context.SaveChanges();
        }
    }
}
