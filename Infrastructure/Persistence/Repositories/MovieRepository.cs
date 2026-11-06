using Application.DTOs.Movie;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class MovieRepository(AppDbContext context) : IMovieRepository
    {
        public async Task<List<MovieEntity>> GetRangeAsync(MovieSearchDto movieSearch, CancellationToken ct)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(m => m.MediaAsset)
                .OrderBy(m => m.Id)
                .Where(m => (string.IsNullOrWhiteSpace(movieSearch.Title) || EF.Functions.Like(m.TitleEntity.Title, $"%{movieSearch.Title}%")) &&
                            (movieSearch.GenreIds.Count == 0 || m.TitleEntity.Genres.Any(g => movieSearch.GenreIds.Contains(g.Id))))
                .Skip(movieSearch.PageIndex * movieSearch.PageSize)
                .Take(movieSearch.PageSize)
                .ToListAsync(ct);
        }

        public async Task<MovieEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await context.Movies
                .Include(m => m.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(m => m.MediaAsset)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task SaveUpdateAsync(CancellationToken ct)
        {
            await context.SaveChangesAsync(ct);
        }

        public async Task UpdateDurationAsync(int id, int duration, CancellationToken ct)
        {
            await context.Movies
                .Where(m => m.Id == id)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(m => m.DurationInSeconds, duration), ct);
        }
        public async Task AddAsync(MovieEntity entity, CancellationToken ct)
        {
            context.Movies.Add(entity);
            await context.SaveChangesAsync(ct);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            int affectedRows = await context.Titles
               .Where(t => t.Movie != null && t.Movie.Id == id)
               .ExecuteDeleteAsync(ct);

            return affectedRows > 0;
        }

    }
}
