using Application.DTOs.MediaAsset;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MediaAssetController(IMediaAssetService mediaAssetService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> GetList()
        {
            List<MediaAssetListDto> result = await mediaAssetService.GetListAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult> GetTranscodeQueue()
        {
            List<TranscodeQueueDto> result = await mediaAssetService.GetTranscodeQueueAsync();
            return Ok(result);
        }

    }
}
