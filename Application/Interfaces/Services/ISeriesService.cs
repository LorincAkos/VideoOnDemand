using Application.DTOs.Catalog;
using Application.DTOs.Page;
using Application.DTOs.Series;

namespace Application.Interfaces.Services
{
    public interface ISeriesService
    {
        Task<SeriesDto?> GetAsync(int id, CancellationToken ct);
        Task<PagedResultDto<CatalogDto>> GetRangeAsync(SeriesSearchDto seriesSearch, CancellationToken ct);
        Task<PagedResultDto<SeriesListDto>> GetListAsync(SeriesSearchDto seriesSearch, CancellationToken ct);
        Task AddAsync(SeriesAddDto dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, SeriesUpdateDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
