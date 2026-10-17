using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Genre;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class GenreService(IGenreRepository genreRepository) : IGenreService
    {
        public async Task<List<GenreDto>> GetRangeAsync()
        {
            List<GenreEntity> genres = await genreRepository.GetRangeAsync();

            return [.. genres.Select(g => new GenreDto { Id = g.Id, Name = g.Name })];
        }

        public async Task AddAsync(GenreEditDto dto)
        {
            GenreEntity entity = new() { Name = dto.Name };
            await genreRepository.AddAsync(entity);
        }

        public async Task<bool> UpdateAsync(int id, GenreEditDto dto)
        {
            GenreEntity? entity = await genreRepository.GetAsync(id);

            if (entity is null)
            {
                return false;
            }

            entity.Name = dto.Name;

            await genreRepository.SaveUpdateAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await genreRepository.DeleteAsync(id);
        }
    }
}
