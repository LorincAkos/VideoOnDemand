using Application.DTOs.Episode;
using Application.DTOs.Season;
using Application.DTOs.Series;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class SeriesService(ISeriesRepository seriesRepository, IGenreRepository genreRepository) : ISeriesService
    {
        public async Task<SeriesDto?> GetAsync(int id)
        {
            SeriesEntity? entity = await seriesRepository.GetAsync(id);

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
                            HasRawVideo = !(e.MediaAsset.Status == MediaAssetStatus.NoFile)
                        })],
                    })],
                };
            }
            return null;
        }

        public async Task<List<SeriesDto>> GetRangeAsync(SeriesSearchDto seriesSearchDto)
        {
            List<SeriesEntity> entities = await seriesRepository.GetRangeAsync(seriesSearchDto.Highlight, seriesSearchDto.Genres);

            return [.. entities.Select(s => new SeriesDto
            {
                Id = s.Id,
                Title = s.TitleEntity.Title,
                Description = s.TitleEntity.Description,
                ImageUrl = s.TitleEntity.ImageUrl,
                ReleaseDate = s.TitleEntity.ReleaseDate,
                Highlight = s.TitleEntity.Highlight,
                Genres = [.. s.TitleEntity.Genres.Select(g => g.Name)],
                Seasons = [.. s.Seasons.Select(se => new SeasonDto {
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
                        })],
                    })],
            })];
        }

        public async Task<List<SeriesListDto>> GetListAsync(SeriesSearchDto seriesSearchDto)
        {
            return await seriesRepository.GetListAsync();
        }

        public async Task AddAsync(SeriesAddDto dto)
        {
            SeriesEntity entity = new()
            {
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
                        DurationInSeconds = e.DurationInSeconds,
                        MediaAsset = new(),
                    })],
                })],
            };

            await seriesRepository.AddAsync(entity);
        }
        public async Task<bool> UpdateAsync(int id, SeriesUpdateDto dto)
        {
            SeriesEntity? entity = await seriesRepository.GetAsync(id);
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

            await seriesRepository.SaveUpdateAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await seriesRepository.DeleteAsync(id);
        }
    }
}
