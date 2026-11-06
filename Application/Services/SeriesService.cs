using Application.DTOs.Catalog;
using Application.DTOs.Episode;
using Application.DTOs.Page;
using Application.DTOs.Season;
using Application.DTOs.Series;
using Application.Enums;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class SeriesService(ISeriesRepository seriesRepository, IGenreRepository genreRepository) : ISeriesService
    {
        public async Task<SeriesDto?> GetAsync(int id, CancellationToken ct)
        {
            SeriesEntity? entity = await seriesRepository.GetAsync(id, ct);

            if (entity != null)
            {
                return new SeriesDto
                {
                    Id = entity.Id,
                    Title = entity.TitleEntity.Title,
                    Description = entity.TitleEntity.Description,
                    ImageUrl = entity.TitleEntity.ImageUrl,
                    ReleaseDate = entity.TitleEntity.ReleaseDate,
                    Highlight = entity.TitleEntity.Highlight,
                    Genres = [.. entity.TitleEntity.Genres.Select(g => g.Name)],
                    Seasons = [.. entity.Seasons.Select(se => new SeasonDto {
                        Id = se.Id,
                        Title = se.Title,
                        Description = se.Description,
                        SeasonNumber = se.SeasonNumber,
                        Episodes = [.. se.Episodes.Select(e => new EpisodeDto {
                            Id =e.Id,
                            Title = e.Title,
                            EpisodeNumber = e.EpisodeNumber,
                            Description =e.Description,
                            DurationInSeconds = e.DurationInSeconds,
                            MediaAssetId = e.MediaAsset.Id,
                            MediaAssetStatus = e.MediaAsset.Status,
                        })],
                    })],
                };
            }
            return null;
        }

        public async Task<PagedResultDto<CatalogDto>> GetRangeAsync(SeriesSearchDto seriesSearch, CancellationToken ct)
        {
            List<SeriesEntity> entities = await seriesRepository.GetRangeAsync(seriesSearch, ct);

            return new()
            {
                Items = [.. entities.Select(s => new CatalogDto
                {
                    Id = s.Id,
                    Type = s.TitleEntity.Type,
                    Title = s.TitleEntity.Title,
                    ImageUrl = s.TitleEntity.ImageUrl,
                    ReleaseDate = s.TitleEntity.ReleaseDate,
                })],
                //TODO: make a method for TotalCount, count gives only the pagesize here
                TotalCount = entities.Count,
            };
        }

        public async Task<List<SeriesListDto>> GetListAsync(SeriesSearchDto seriesSearch, CancellationToken ct)
        {
            List<SeriesEntity> entities = await seriesRepository.GetRangeAsync(seriesSearch, ct);
            int totalEpisodes = 0;
            int uploadedEpisodes = 0;

            return [.. entities.Select(s => new SeriesListDto
            {
                Id = s.Id,
                Title = s.TitleEntity.Title,
                ReleaseDate = s.TitleEntity.ReleaseDate,
                Genres = [.. s.TitleEntity.Genres.Select(g => g.Name)],
                MediaFile = uploadedEpisodes switch
                {
                    0 => MediaFileStatus.None,
                    int uploaded when uploaded == totalEpisodes => MediaFileStatus.Uploaded,
                    _ => MediaFileStatus.Missing
                }
            })];
        }

        public async Task AddAsync(SeriesAddDto dto, CancellationToken ct)
        {
            SeriesEntity entity = new()
            {
                TitleEntity = new()
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    ImageUrl = dto.ImageUrl,
                    ReleaseDate = dto.ReleaseDate,
                    Type = TitleType.Series,
                    Highlight = dto.Highlight,
                    Genres = await genreRepository.GetByNameAsync(dto.GenreNames, ct),
                },
                Seasons = [.. dto.Seasons.Select(s => new SeasonEntity
                {
                    Title = s.Title,
                    Description=s.Description,
                    SeasonNumber=s.SeasonNumber,

                    Episodes= [.. s.Episodes.Select(e => new EpisodeEntity
                    {
                        Title=e.Title,
                        Description = e.Description,
                        EpisodeNumber=e.EpisodeNumber,
                        MediaAsset = new(),
                    })],
                })],
            };

            await seriesRepository.AddAsync(entity, ct);
        }
        public async Task<bool> UpdateAsync(int id, SeriesUpdateDto dto, CancellationToken ct)
        {
            SeriesEntity? entity = await seriesRepository.GetAsync(id, ct);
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

            await seriesRepository.SaveUpdateAsync(ct);
            return true;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            return await seriesRepository.DeleteAsync(id, ct);
        }
    }
}
