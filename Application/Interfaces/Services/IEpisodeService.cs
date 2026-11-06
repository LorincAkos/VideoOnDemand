using Application.DTOs.Episode;

namespace Application.Interfaces.Services
{
    public interface IEpisodeService
    {
        Task<EpisodeDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<EpisodeDto>> GetRangeBySeasonIdAsync(int seasonId, CancellationToken ct);
        Task<bool> AddAsync(int seasonId, EpisodeAddDto dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, EpisodeUpdateDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}
