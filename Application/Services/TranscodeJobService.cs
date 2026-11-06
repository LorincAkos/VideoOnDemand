using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;
using Application.Enums;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class TranscodeJobService(ITranscodeJobRepository transcodeJobRepository, IMediaAssetRepository mediaAssetRepository) : ITranscodeJobService
    {
        public async Task<List<TranscodeJobDto>> GetRangeByMediaAssetId(int id, CancellationToken ct)
        {
            List<TranscodeJobEntity> entities = await transcodeJobRepository.GetJobsByMediaAssetIdAsync(id, ct);

            return [.. entities.Select(j =>
                new TranscodeJobDto
                {
                    Id = j.Id,
                    Status = j.Status,
                    IsForced = j.IsForced,
                    CreatedAt = j.CreatedAt,
                    StartedAt = j.StartedAt,
                    CompletedAt = j.CompletedAt,
                    ErrorMessage = j.ErrorMessage
                })];
        }

        public async Task<List<TranscodeQueueDto>> GetTranscodeQueueAsync(CancellationToken ct)
        {
            List<TranscodeJobEntity> transcodeJobEntities = await transcodeJobRepository.GetActivejobsAsync(ct);
            List<MediaAssetEntity> mediaAssetEntities = await mediaAssetRepository.GetWaitingTranscodesAsync(ct);

            List<TranscodeQueueDto> activeJobs = [.. transcodeJobEntities.Select(t => new TranscodeQueueDto
            {
                MediaAssetId = t.MediaAssetId,
                JobId = t.Id,
                Title = GetTitle(t.MediaAsset),
                Type = t.MediaAsset.MovieId is null ? TitleType.Series : TitleType.Movie,
                IsForced = t.IsForced,
                Status = t.Status == TranscodeStatus.Pending ? TranscodeQueueStatus.Pending : TranscodeQueueStatus.Processing,
            })];

            List<TranscodeQueueDto> waitingJobs = [.. mediaAssetEntities.Select(m => new TranscodeQueueDto
            {

                MediaAssetId = m.Id,
                JobId = null,
                Title = GetTitle(m),
                Type = m.MovieId is null ? TitleType.Series : TitleType.Movie,
                IsForced = false,
                Status = TranscodeQueueStatus.Waiting,
            })];

            return [.. activeJobs.Concat(waitingJobs)
                .OrderBy(x => x.Status == TranscodeQueueStatus.Processing ? 0 :
                              x.Status == TranscodeQueueStatus.Pending ? 1 : 2)];
        }

        private static string GetTitle(MediaAssetEntity entity)
        {
            return entity.Movie == null ?
                entity.Episode == null ? "Title fetch error"
                : entity.Episode.Season.Series.TitleEntity.Title + "/S" + entity.Episode.Season.SeasonNumber + "/E" + entity.Episode.EpisodeNumber
                : entity.Movie.TitleEntity.Title;
        }
    }
}
