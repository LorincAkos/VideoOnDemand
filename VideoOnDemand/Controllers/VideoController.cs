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
        [HttpGet("{videoId}/{*path}")]
        public IActionResult GetHls(string videoId, string? path)
        {
            var result = videoService.GetHlsFile(videoId, path);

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
