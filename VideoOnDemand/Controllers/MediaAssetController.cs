using Application.DTOs.MediaAsset;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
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
        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpGet]
        public async Task<ActionResult> GetList(CancellationToken ct)
        {
            List<MediaAssetListDto> result = await mediaAssetService.GetListAsync(ct);
            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost("{mediaAssetId}")]
        public async Task<ActionResult> ForcedTranscode(int mediaAssetId, CancellationToken ct)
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
                    int result = await response.Content.ReadFromJsonAsync<int>(ct);

                    return Accepted(result);
                }
                return StatusCode((int)response.StatusCode);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, "Transcode Worker is unavailable.");
            }
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteFiles(int id, CancellationToken ct)
        {
            bool result = await mediaAssetService.DeleteFilesAsync(id, ct);

            return result ? NoContent() : Conflict("Media asset is queued or being processed.");
        }

    }
}
