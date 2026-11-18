using Application.DTOs.Series;
using Application.Enums;
using Application.Interfaces.Repositories;
using Application.Models.QueryResults;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class SeriesRepository(AppDbContext context) : ISeriesRepository
    {
        public async Task<FilteredMediaResult<SeriesEntity>> GetRangeAsync(SeriesSearchDto seriesSearch, CancellationToken ct)
        {
            IQueryable<SeriesEntity> query = context.Series
                .AsNoTracking()
                .Where(s => (string.IsNullOrWhiteSpace(seriesSearch.Title) || EF.Functions.Like(s.TitleEntity.Title, $"%{seriesSearch.Title}%"))
                            && (seriesSearch.GenreIds.Count == 0 || s.TitleEntity.Genres.Any(g => seriesSearch.GenreIds.Contains(g.Id))));

            int totalCount = await query.CountAsync(ct);

            List<SeriesEntity> items = await query
                .Include(s => s.TitleEntity)
                    .ThenInclude(t => t.Genres)
                .OrderBy(s => s.Id)
                .Skip(seriesSearch.PageIndex * seriesSearch.PageSize)
                .Take(seriesSearch.PageSize)
                .ToListAsync(ct);

            return new(items, totalCount);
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

        public async Task<Dictionary<int, MediaFileStatus>> GetMediaFileStatusesAsync(List<int> ids, CancellationToken ct)
        {
            return (await context.Series
                .OrderBy(s => s.Id)
                .Where(s => ids.Contains(s.Id))
                .Select(s => new
                {
                    s.Id,
                    TotalEpisodes = s.Seasons
                        .SelectMany(se => se.Episodes)
                        .Count(),

                    UploadedEpisodes = s.Seasons
                        .SelectMany(se => se.Episodes)
                        .Count(e => e.MediaAsset.Status != MediaAssetStatus.NoFile)
                })
                .ToListAsync(ct))
                .ToDictionary(
                    s => s.Id,
                    s => s.UploadedEpisodes switch
                    {
                        0 => MediaFileStatus.None,
                        int uploaded when uploaded == s.TotalEpisodes => MediaFileStatus.Uploaded,
                        _ => MediaFileStatus.Missing
                    }
                );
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
               .Where(t => t.Series != null && t.Series.Id == id)
               .ExecuteDeleteAsync(ct);

            return affectedRows > 0;
        }

        public async Task<bool> ExistAsync(int id, CancellationToken ct)
        {
            return await context.Series.AnyAsync(s => s.Id == id, ct);
        }
    }
}
