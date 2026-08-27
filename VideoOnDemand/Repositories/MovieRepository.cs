using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Context;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Models.Enums;
using VideoOnDemand.Repositories.Interfaces;

namespace VideoOnDemand.Repositories
{
    public class MovieRepository(AppDbContext context) : IMovieRepository
    {
        public List<MovieEntity> GetRange(HighlightType highlightType)
        {
            List<MovieEntity> data = [
                ..context.Movies
                .Include(m => m.TitleEntity)
                .Where(m => highlightType.HasFlag(m.TitleEntity.Highlight))
                ];

            return data;
        }

        public MovieEntity Get(int id)
        {
            return context.Movies
                .Include(m => m.TitleEntity)
                .First(m => m.Id == id);
        }

        public void Update(MovieEntity entity)
        {
            context.Movies.Update(entity);
            context.SaveChanges();
        }

        public void Add(MovieEntity entity)
        {
            context.Movies.Add(entity);
            context.SaveChanges();
        }

        public void Delete(MovieEntity entity)
        {
            context.Movies.Remove(entity);
            context.SaveChanges();
        }

    }
}
