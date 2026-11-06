using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController(IVideoService videoService) : ControllerBase
    {
        [Authorize]
        [HttpGet("{mediaAssetId}/{**path}")]
        public IActionResult GetHls(int mediaAssetId, string? path, CancellationToken ct)
        {

            var result = videoService.GetHlsFile(mediaAssetId, path, ct);

            if (!result.Success)
            {
                return result.Error switch
                {
                    "Invalid path" => BadRequest(result.Error),
                    "Not found" => NotFound(),
                    _ => BadRequest()
                };
            }

            return PhysicalFile(
                result.FullPath!,
                result.ContentType!,
                enableRangeProcessing: true
            );
        }

    }
}
