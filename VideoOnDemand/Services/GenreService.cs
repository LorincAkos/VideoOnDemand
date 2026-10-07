using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Models.Entities;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Services
{
    public class GenreService(IGenreRepository genreRepository) : IGenreService
    {
        public async Task<List<GenreDto>> GetRangeAsync()
        {
            List<GenreEntity> genres = await genreRepository.GetRangeAsync();

            return [.. genres.Select(g => new GenreDto { Name = g.Name})];
        }

        public async Task AddAsync(GenreDto dto)
        {
            GenreEntity entity = new() { Name = dto.Name };
            await genreRepository.AddAsync(entity);
        }
    }
}
