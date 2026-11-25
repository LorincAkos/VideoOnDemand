using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Clients;
using VideoOnDemand.Models.DTOs.Upload;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UploadController(IUploadService uploadService, TranscodeWorkerClient workerClient, ILogger<UploadController> logger) : ControllerBase
    {
        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult<UploadSessionDto>> Add([FromBody] CreateUploadDto dto, CancellationToken ct)
        {
            try
            {
                UploadSessionDto result = await uploadService.CreateAsync(dto, ct);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpGet("{uploadId:int}")]
        public async Task<ActionResult> GetById(int uploadId, CancellationToken ct)
        {
            UploadSessionDto? result = await uploadService.GetAsync(uploadId, ct);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpGet("{mediaAssetId:int}")]
        public async Task<ActionResult> GetByMediaAssetId(int mediaAssetId, CancellationToken ct)
        {
            UploadSessionDto? result = await uploadService.GetByMediaAssetIdAsync(mediaAssetId, ct);

            if (result is null)
                return NoContent();

            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{uploadId:int}/chunks/{index:int}")]
        [RequestSizeLimit(12 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 12 * 1024 * 1024)]
        public async Task<IActionResult> UploadChunk(int uploadId, int index, IFormFile file, CancellationToken ct)
        {
            if (file is null
                || file.Length == 0
                || file.Length > 10 * 1024 * 1024)
            {
                return BadRequest("Invalid chunk size.");
            }

            try
            {
                await using Stream stream = file.OpenReadStream();

                await uploadService.UploadChunkAsync(uploadId, index, stream, ct);

                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost("{uploadId:int}")]
        public async Task<IActionResult> Complete(int uploadId, CancellationToken ct)
        {
            int mediaAssetId;
            try
            {
                mediaAssetId = await uploadService.CompleteAsync(uploadId, ct);

            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }

            try
            {
                await workerClient.ForcedTranscodeAsync(mediaAssetId);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(
                    ex,
                    "Upload completed, but transcoding could not be queued for MediaAsset {MediaAssetId}",
                    mediaAssetId);
                return Ok(new
                {
                    message = "File uploaded successfully, but automatic transcoding could not be started.",
                    transcodingQueued = false
                });
            }

            return Ok(new
            {
                message = "File uploaded successfully.",
                transcodingQueued = true
            });
        }


        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{uploadId:int}")]
        public async Task<IActionResult> Delete(int uploadId, CancellationToken ct)
        {
            bool result = await uploadService.DeleteAsync(uploadId, ct);
            if (result)
            {
                return NoContent();
            }
            return Conflict();
        }
    }
}
