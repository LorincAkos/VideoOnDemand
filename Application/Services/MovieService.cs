using Application.DTOs.Catalog;
using Application.DTOs.Movie;
using Application.DTOs.Page;
using Application.Enums;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Models.QueryResults;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class MovieService(
        IMovieRepository movieRepository,
        IGenreRepository genreRepository,
        IMediaFileService mediaFileService,
        IMediaAssetRepository mediaAssetRepository) : IMovieService
    {
        public async Task<MovieDto?> GetAsync(int id, CancellationToken ct)
        {
            MovieEntity? entity = await movieRepository.GetByIdAsync(id, ct);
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
                    MediaAssetStatus = entity.MediaAsset.Status,
                };
            }
            return null;
        }

        public async Task<MovieDto?> GetByMediaAssetIdAsync(int mediaAssetId, CancellationToken ct)
        {
            MovieEntity? entity = await movieRepository.GetByMediaAssetIdAsync(mediaAssetId, ct);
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
                    MediaAssetStatus = entity.MediaAsset.Status,
                };
            }
            return null;
        }

        public async Task<PagedResultDto<CatalogDto>> GetRangeAsync(MovieSearchDto movieSearch, CancellationToken ct)
        {
            FilteredMediaResult<MovieEntity> result = await movieRepository.GetRangeAsync(movieSearch, ct);

            return new()
            {
                Items = [.. result.FilteredItems.Select(m => new CatalogDto
                {
                    Id = m.Id,
                    Type = m.TitleEntity.Type,
                    Title = m.TitleEntity.Title,
                    ImageUrl = m.TitleEntity.ImageUrl,
                    ReleaseDate = m.TitleEntity.ReleaseDate,
                })],
                TotalCount = result.TotalCount,
            };
        }

        public async Task<List<MovieListDto>> GetListAsync(MovieSearchDto movieSearch, CancellationToken ct)
        {
            FilteredMediaResult<MovieEntity> result = await movieRepository.GetRangeAsync(movieSearch, ct);


            return [.. result.FilteredItems.Select(m => new MovieListDto
            {
                Id = m.Id,
                Title = m.TitleEntity.Title,
                ReleaseDate = m.TitleEntity.ReleaseDate,
                Genres = [.. m.TitleEntity.Genres.Select(g => g.Name)],
                MediaAssetId = m.MediaAsset.Id,
                MediaFile = m.MediaAsset.Status == MediaAssetStatus.NoFile ? MediaFileStatus.None : MediaFileStatus.Uploaded
            })];
        }

        public async Task AddAsync(MovieAddDto dto, CancellationToken ct)
        {
            MovieEntity entity = new()
            {
                TitleEntity = new()
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    ImageUrl = dto.ImageUrl,
                    ReleaseDate = dto.ReleaseDate,
                    Type = TitleType.Movie,
                    Highlight = dto.Highlight,
                    Genres = await genreRepository.GetByNameAsync(dto.GenreNames, ct),
                },
                MediaAsset = new() { }

            };

            await movieRepository.AddAsync(entity, ct);
        }

        public async Task<bool> UpdateAsync(int id, MovieUpdateDto dto, CancellationToken ct)
        {
            MovieEntity? entity = await movieRepository.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return false;
            }

            entity.TitleEntity.Title = dto.Title;
            entity.TitleEntity.Description = dto.Description;
            entity.TitleEntity.ImageUrl = dto.ImageUrl;
            entity.TitleEntity.ReleaseDate = dto.ReleaseDate;
            entity.TitleEntity.Highlight = dto.Highlight;
            entity.TitleEntity.Genres = await genreRepository.GetByNameAsync(dto.GenreNames, ct);

            await movieRepository.SaveUpdateAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            MovieEntity entity = await movieRepository.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException();

            if (entity.MediaAsset is not null)
            {
                if (!await mediaAssetRepository.TryMarkAsDeletingAsync([entity.MediaAsset.Id], ct))
                {
                    return false;
                }

                try
                {
                    mediaFileService.DeleteAll(entity.MediaAsset);

                    return await movieRepository.DeleteAsync(entity.Id, ct);

                }
                catch
                {
                    await mediaAssetRepository.MarkDeletionFailedAsync(entity.MediaAsset.Id, ct);
                    throw;
                }
            }

            return await movieRepository.DeleteAsync(entity.Id, ct);

        }
    }
}
