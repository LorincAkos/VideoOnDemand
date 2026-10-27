using Application.DTOs.MediaAsset;
using Application.DTOs.Transcode;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TranscodeJobController(ITranscodeJobService transcodeJobService) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<ActionResult> GetLogsByMediaAssetId(int id)
        {
            List<TranscodeJobDto> result = await transcodeJobService.GetRangeByMediaAssetId(id);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult> GetTranscodeQueue()
        {
            List<TranscodeQueueDto> result = await transcodeJobService.GetTranscodeQueueAsync();
            return Ok(result);
        }
    }

}
