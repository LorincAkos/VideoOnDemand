using Application.DTOs.Movie;
using Application.Enums;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class MovieService(IMovieRepository movieRepository, IGenreRepository genreRepository, IMediaFileService mediaFileService,IMediaAssetRepository mediaAssetRepository) : IMovieService
    {
        public async Task<MovieDto?> GetAsync(int id)
        {
            MovieEntity? entity = await movieRepository.GetByIdAsync(id);
            if (entity is not null)
            {
                return new MovieDto
                {
                    Id = entity.Id,
                    Title = entity.TitleEntity.Title,
                    Description = entity.TitleEntity.Description,
                    ImageUrl = entity.TitleEntity.ImageUrl,
                    ReleaseDate = entity.TitleEntity.ReleaseDate,
                    Highlight = entity.TitleEntity.Highlight,
                    Genres = [.. entity.TitleEntity.Genres.Select(g => g.Name)],
                    DurationInSeconds = entity.DurationInSeconds,
                    MediaAssetId = entity.MediaAsset.Id,
                };
            }
            return null;
        }

        public async Task<List<MovieDto>> GetRangeAsync(MovieSearchDto movieSearchDto)
        {
            List<MovieEntity> entities = await movieRepository.GetRangeAsync(movieSearchDto.Highlight);


            return [.. entities.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.TitleEntity.Title,
                Description = m.TitleEntity.Description,
                ImageUrl = m.TitleEntity.ImageUrl,
                ReleaseDate = m.TitleEntity.ReleaseDate,
                Highlight = m.TitleEntity.Highlight,
                Genres = [.. m.TitleEntity.Genres.Select(g => g.Name)],
                DurationInSeconds = m.DurationInSeconds
            })];
        }

        public async Task<List<MovieListDto>> GetListAsync(MovieSearchDto movieSearch)
        {
            List<MovieEntity> entities = await movieRepository.GetRangeAsync(movieSearch.Highlight);


            return [.. entities.Select(m => new MovieListDto
            {
                Id = m.Id,
                Title = m.TitleEntity.Title,
                ReleaseDate = m.TitleEntity.ReleaseDate,
                Genres = [.. m.TitleEntity.Genres.Select(g => g.Name)],
                MediaAssetId = m.MediaAsset.Id,
                MediaFile = m.MediaAsset.Status == MediaAssetStatus.NoFile ? MediaFileStatus.None : MediaFileStatus.Uploaded
            })];
        }

        public async Task AddAsync(MovieAddDto dto)
        {
            MovieEntity entity = new()
            {
                DurationInSeconds = dto.DurationInSeconds,
                TitleEntity = new()
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    ImageUrl = dto.ImageUrl,
                    ReleaseDate = dto.ReleaseDate,
                    Type = TitleType.Movie,
                    Highlight = dto.Highlight,
                    Genres = await genreRepository.GetByNameAsync(dto.GenreNames),
                },
                MediaAsset = new() { }

            };

            await movieRepository.AddAsync(entity);
        }

        public async Task<bool> UpdateAsync(int id, MovieUpdateDto dto)
        {
            MovieEntity? entity = await movieRepository.GetByIdAsync(id);

            if (entity is null)
            {
                return false;
            }

            entity.TitleEntity.Title = dto.Title;
            entity.TitleEntity.Description = dto.Description;
            entity.TitleEntity.ImageUrl = dto.ImageUrl;
            entity.TitleEntity.ReleaseDate = dto.ReleaseDate;
            entity.TitleEntity.Highlight = dto.Highlight;
            entity.TitleEntity.Genres = await genreRepository.GetByNameAsync(dto.GenreNames);
            entity.DurationInSeconds = dto.DurationInSeconds;

            await movieRepository.SaveUpdateAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            MovieEntity movie = await movieRepository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException();

            if (movie.MediaAsset is not null)
            {
                if (!await mediaAssetRepository.TryMarkAsDeletingAsync(movie.MediaAsset.Id))
                    return false;

                try
                {
                    mediaFileService.DeleteAll(movie.MediaAsset);

                    return await movieRepository.DeleteAsync(movie.Id);

                }
                catch
                {
                    await mediaAssetRepository.SetDeletingFalseAsync(movie.MediaAsset.Id);
                    throw;
                }
            }

            return await movieRepository.DeleteAsync(movie.Id);

        }
    }
}
