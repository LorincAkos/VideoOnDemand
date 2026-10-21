using Application.DTOs.MediaAsset;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VideoOnDemand.Clients;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MediaAssetController(IMediaAssetService mediaAssetService, TranscodeWorkerClient workerClient) : ControllerBase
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

        [HttpPost("{mediaAssetId}")]
        public async Task<ActionResult> ForcedTranscode(int mediaAssetId)
        {
            try
            {
                HttpResponseMessage response = await workerClient.ForcedTranscodeAsync(mediaAssetId);

                if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    return Conflict();
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Accepted)
                {
                    int result = await response.Content.ReadFromJsonAsync<int>();

                    return Accepted(result);
                }
                return StatusCode((int)response.StatusCode);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, "Transcode Worker is unavailable.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteFiles(int id)
        {
            bool result = await mediaAssetService.DeleteFilesAsync(id);

            return result ? NoContent() : Conflict("Media asset is queued or being processed.");
        }

    }
}
