using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Clients;
using VideoOnDemand.Models.DTOs.Upload;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController(IUploadService uploadService, TranscodeWorkerClient workerClient, ILogger<UploadController> logger) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<UploadSessionDto>> Create(
        [FromBody] CreateUploadDto dto,
        CancellationToken cancellationToken)
        {
            try
            {
                UploadSessionDto session = await uploadService.CreateAsync(
                    dto,
                    cancellationToken);

                return Ok(session);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{uploadId:int}")]
        public async Task<ActionResult<UploadSessionDto>> Get(
            int uploadId,
            CancellationToken cancellationToken)
        {
            UploadSessionDto? session = await uploadService.GetAsync(
                uploadId,
                cancellationToken);

            if (session is null)
                return NotFound();

            return Ok(session);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{uploadId:int}/chunks/{index:int}")]
        [RequestSizeLimit(12 * 1024 * 1024)]
        [RequestFormLimits(
            MultipartBodyLengthLimit = 12 * 1024 * 1024)]
        public async Task<IActionResult> UploadChunk(
            int uploadId,
            int index,
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0 ||
                file.Length > 10 * 1024 * 1024)
            {
                return BadRequest("Invalid chunk size.");
            }

            try
            {
                await using Stream stream = file.OpenReadStream();

                await uploadService.UploadChunkAsync(
                    uploadId,
                    index,
                    stream,
                    cancellationToken);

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

        [Authorize(Roles = "Admin")]
        [HttpPost("{uploadId:int}/complete")]
        public async Task<IActionResult> Complete(
            int uploadId,
            CancellationToken cancellationToken)
        {
            int mediaAssetId;
            try
            {
                mediaAssetId = await uploadService.CompleteAsync(
                    uploadId,
                    cancellationToken);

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
    }
}
