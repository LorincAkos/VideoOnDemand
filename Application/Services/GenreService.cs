using Application.DTOs.Genre;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class GenreService(IGenreRepository genreRepository) : IGenreService
    {
        public async Task<List<GenreDto>> GetRangeAsync(CancellationToken ct)
        {
            List<GenreEntity> genres = await genreRepository.GetRangeAsync(ct);

            return [.. genres.Select(g => new GenreDto { Id = g.Id, Name = g.Name })];
        }

        public async Task<GenreDto?> GetAsync(int id, CancellationToken ct)
        {
            GenreEntity? entity = await genreRepository.GetAsync(id, ct);
            if (entity is null)
            {
                return null;
            }
            return new()
            {
                Id = entity.Id,
                Name = entity.Name,
            };
        }

        public async Task AddAsync(GenreEditDto dto, CancellationToken ct)
        {
            GenreEntity entity = new() { Name = dto.Name };
            await genreRepository.AddAsync(entity, ct);
        }

        public async Task<bool> UpdateAsync(int id, GenreEditDto dto, CancellationToken ct)
        {
            GenreEntity? entity = await genreRepository.GetAsync(id, ct);

            if (entity is null)
            {
                return false;
            }

            entity.Name = dto.Name;

            await genreRepository.SaveUpdateAsync(ct);
            return true;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            return await genreRepository.DeleteAsync(id, ct);
        }
    }
}
