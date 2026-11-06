using Application.DTOs.Season;

namespace Application.Interfaces.Services
{
    public interface ISeasonService
    {
        Task<SeasonDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<SeasonDto>> GetRangeBySeriesIdAsync(int seriesId, CancellationToken ct);
        Task<bool> AddAsync(int seriesId, SeasonAddDto dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, SeasonUpdateDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
