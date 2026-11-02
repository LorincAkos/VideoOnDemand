using Application.DTOs.Movie;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class MovieRepository(AppDbContext context) : IMovieRepository
    {
        public async Task<List<MovieEntity>> GetRangeAsync(MovieSearchDto search)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(m => m.MediaAsset)
                .OrderBy(m => m.Id)
                .Where(m => (string.IsNullOrWhiteSpace(search.Title) || EF.Functions.Like(m.TitleEntity.Title, $"%{search.Title}%")) &&
                            (search.GenreIds.Count == 0 || m.TitleEntity.Genres.Any(g => search.GenreIds.Contains(g.Id))))
                .Skip(search.PageIndex * search.PageSize)
                .Take(search.PageSize)
                .ToListAsync();
        }

        public async Task<MovieEntity?> GetByIdAsync(int id)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(m => m.MediaAsset)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task SaveUpdateAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task UpdateDurationAsync(int id, int duration)
        {
            await context.Movies
                .Where(m => m.Id == id)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(m => m.DurationInSeconds, duration));
        }
        public async Task AddAsync(MovieEntity entity)
        {
            context.Movies.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int affectedRows = await context.Titles
               .Where(t => t.Movie != null && t.Movie.Id == id)
               .ExecuteDeleteAsync();

            return affectedRows > 0;
        }

    }
}
