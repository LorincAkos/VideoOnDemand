using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ITranscodeJobService
    {
        public Task<List<TranscodeJobDto>> GetRangeByMediaAssetId(int id);
        public Task<List<TranscodeQueueDto>> GetTranscodeQueueAsync();
    }
}
