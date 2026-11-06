using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ITranscodeJobService
    {
        public Task<List<TranscodeJobDto>> GetRangeByMediaAssetId(int id, CancellationToken ct);
        public Task<List<TranscodeQueueDto>> GetTranscodeQueueAsync(CancellationToken ct);
    }
}
