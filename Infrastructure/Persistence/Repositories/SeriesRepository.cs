using Application.DTOs.Series;
using Application.Enums;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class SeriesRepository(AppDbContext context) : ISeriesRepository
    {
        public async Task<List<SeriesEntity>> GetRangeAsync(SeriesSearchDto seriesSearch, CancellationToken ct)
        {
            return await context.Series
                .Include(s => s.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .OrderBy(s => s.Id)
                .Where(s => (string.IsNullOrWhiteSpace(seriesSearch.Title) || EF.Functions.Like(s.TitleEntity.Title, $"%{seriesSearch.Title}%"))
                            && (seriesSearch.GenreIds.Count == 0 || s.TitleEntity.Genres.Any(g => seriesSearch.GenreIds.Contains(g.Id))))
                .Skip(seriesSearch.PageIndex * seriesSearch.PageSize)
                .Take(seriesSearch.PageSize)
                .ToListAsync(ct);
        }

        public async Task<SeriesEntity?> GetAsync(int id, CancellationToken ct)
        {
            return await context.Series
                .Include(s => s.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .Include(s => s.Seasons)
                  .ThenInclude(se => se.Episodes)
                      .ThenInclude(ep => ep.MediaAsset)
                .FirstOrDefaultAsync(s => s.Id.Equals(id), ct);
        }

        public async Task<List<SeriesListDto>> GetListAsync(SeriesSearchDto seriesSearch, CancellationToken ct)
        {
            return [.. (await context.Series
                .OrderBy(s => s.Id)
                .Where(s => (string.IsNullOrWhiteSpace(seriesSearch.Title) || EF.Functions.Like(s.TitleEntity.Title, $"%{seriesSearch.Title}%"))
                            && (seriesSearch.GenreIds.Count == 0 || s.TitleEntity.Genres.Any(g => seriesSearch.GenreIds.Contains(g.Id))))
                .Skip(seriesSearch.PageIndex * seriesSearch.PageSize)
                .Take(seriesSearch.PageSize)
                .Select(s => new
                {
                    s.Id,
                    s.TitleEntity.Title,
                    Genres = s.TitleEntity.Genres.Select(g => g.Name),
                    s.TitleEntity.ReleaseDate,
                    TotalEpisodes = s.Seasons
                        .SelectMany(se => se.Episodes)
                        .Count(),

                    UploadedEpisodes = s.Seasons
                        .SelectMany(se => se.Episodes)
                        .Count(e => e.MediaAsset.Status != MediaAssetStatus.NoFile)
                })
                .ToListAsync(ct))
                .Select(s => new SeriesListDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    ReleaseDate = s.ReleaseDate,
                    Genres = [.. s.Genres],
                    MediaFile =
                        s.UploadedEpisodes == 0
                            ? MediaFileStatus.None
                            : s.UploadedEpisodes == s.TotalEpisodes
                                ? MediaFileStatus.Uploaded
                                : MediaFileStatus.Missing
                })];
        }
        public async Task AddAsync(SeriesEntity entity, CancellationToken ct)
        {
            context.Series.Add(entity);
            await context.SaveChangesAsync(ct);
        }

        public async Task SaveUpdateAsync(CancellationToken ct)
        {
            await context.SaveChangesAsync(ct);
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            int affectedRows = await context.Titles
               .Where(t => t.Movie != null && t.Movie.Id == id)
               .ExecuteDeleteAsync(ct);

            return affectedRows > 0;
        }

        public async Task<bool> ExistAsync(int id, CancellationToken ct)
        {
            return await context.Series.AnyAsync(s => s.Id == id, ct);
        }
    }
}
