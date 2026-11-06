using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TranscodeJobController(ITranscodeJobService transcodeJobService) : ControllerBase
    {
        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpGet("{id}")]
        public async Task<ActionResult> GetLogsByMediaAssetId(int id, CancellationToken ct)
        {
            List<TranscodeJobDto> result = await transcodeJobService.GetRangeByMediaAssetId(id, ct);
            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpGet]
        public async Task<ActionResult> GetTranscodeQueue(CancellationToken ct)
        {
            List<TranscodeQueueDto> result = await transcodeJobService.GetTranscodeQueueAsync(ct);
            return Ok(result);
        }
    }

}
