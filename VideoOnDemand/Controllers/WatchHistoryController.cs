using Application.DTOs.Page;
using Application.DTOs.WatchHistory;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace VideoOnDemand.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class WatchHistoryController(IWatchHistoryService watchHistoryService) : ControllerBase
    {
        [HttpGet("movies/{movieId:int}/state")]
        public async Task<ActionResult<MovieWatchStateDto>> GetMovieState(
        int movieId,
        CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await watchHistoryService.GetMovieStateAsync(
                userId,
                movieId,
                cancellationToken);

            if (result is null)
            {
                return NotFound(new
                {
                    message = "Movie not found."
                });
            }

            return Ok(result);
        }

        [HttpGet("series/{seriesId:int}/state")]
        public async Task<ActionResult<SeriesWatchStateDto>> GetSeriesState(
            int seriesId,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await watchHistoryService.GetSeriesStateAsync(
                userId,
                seriesId,
                cancellationToken);

            if (result is null)
            {
                return NotFound(new
                {
                    message = "Series not found."
                });
            }

            return Ok(result);
        }

        [HttpGet("media-assets/{mediaAssetId:int}/progress")]
        public async Task<ActionResult<WatchProgressDto>> GetProgress(
            int mediaAssetId,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await watchHistoryService.GetProgressAsync(
                userId,
                mediaAssetId,
                cancellationToken);

            if (result is null)
            {
                return NotFound(new
                {
                    message = "Media asset not found."
                });
            }

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<WatchListItemDto>>>
            GetRange(
                [FromQuery] WatchListSearchDto search,
                CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await watchHistoryService.GetRangeAsync(
                userId,
                search,
                cancellationToken);

            return Ok(result);
        }

        [HttpPut("movies/{movieId:int}/state")]
        public async Task<IActionResult> SetMovieState(
            int movieId,
            [FromBody] WatchStateUpdateDto dto,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var found = await watchHistoryService.SetMovieStateAsync(
                userId,
                movieId,
                dto.State!.Value,
                cancellationToken);

            if (!found)
            {
                return NotFound(new
                {
                    message = "Movie not found."
                });
            }

            return NoContent();
        }

        [HttpPut("series/{seriesId:int}/state")]
        public async Task<IActionResult> SetSeriesState(
            int seriesId,
            [FromBody] WatchStateUpdateDto dto,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var found = await watchHistoryService.SetSeriesStateAsync(
                userId,
                seriesId,
                dto.State!.Value,
                cancellationToken);

            if (!found)
            {
                return NotFound(new
                {
                    message = "Series not found."
                });
            }

            return NoContent();
        }

        [HttpPut("media-assets/{mediaAssetId:int}/progress")]
        public async Task<IActionResult> SaveProgress(
            int mediaAssetId,
            [FromBody] WatchProgressUpdateDto dto,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var found = await watchHistoryService.SaveProgressAsync(
                userId,
                mediaAssetId,
                dto,
                cancellationToken);

            if (!found)
            {
                return NotFound(new
                {
                    message = "Media asset not found."
                });
            }

            return NoContent();
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out userId);
        }
    }
}
