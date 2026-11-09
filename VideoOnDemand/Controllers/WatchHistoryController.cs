using Application.DTOs.Catalog;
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
        public async Task<ActionResult> GetMovieState(int movieId, CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            MovieWatchStateDto? result = await watchHistoryService.GetMovieStateAsync(userId, movieId, ct);

            if (result is null)
            {
                return NotFound(new { message = "Movie not found." });
            }

            return Ok(result);
        }

        [HttpGet("series/{seriesId:int}/state")]
        public async Task<ActionResult> GetSeriesState(int seriesId, CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            SeriesWatchStateDto? result = await watchHistoryService.GetSeriesStateAsync(userId, seriesId, ct);

            if (result is null)
            {
                return NotFound(new { message = "Series not found." });
            }

            return Ok(result);
        }

        [HttpGet("media-assets/{mediaAssetId:int}/progress")]
        public async Task<ActionResult> GetProgress(int mediaAssetId, CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            WatchProgressDto? result = await watchHistoryService.GetProgressAsync(userId, mediaAssetId, ct);

            if (result is null)
            {
                return NotFound(new { message = "Media asset not found." });
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetRange(WatchListSearchDto search, CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            PagedResultDto<CatalogDto> result = await watchHistoryService.GetRangeAsync(userId, search, ct);

            return Ok(result);
        }

        [HttpPut("movies/{movieId:int}/state")]
        public async Task<IActionResult> SetMovieState(int movieId, [FromBody] WatchStateUpdateDto dto, CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            bool found = await watchHistoryService.SetMovieStateAsync(userId, movieId, dto.State!.Value, ct);

            if (!found)
            {
                return NotFound(new { message = "Movie not found." });
            }

            return NoContent();
        }

        [HttpPut("series/{seriesId:int}/state")]
        public async Task<IActionResult> SetSeriesState(int seriesId, [FromBody] WatchStateUpdateDto dto, CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            bool found = await watchHistoryService.SetSeriesStateAsync(userId, seriesId, dto.State!.Value, ct);

            if (!found)
            {
                return NotFound(new { message = "Series not found." });
            }

            return NoContent();
        }

        [HttpPut("media-assets/{mediaAssetId:int}/progress")]
        public async Task<IActionResult> SaveProgress(int mediaAssetId, [FromBody] WatchProgressUpdateDto dto, CancellationToken ct)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            bool found = await watchHistoryService.SaveProgressAsync(userId, mediaAssetId, dto, ct);

            if (!found)
            {
                return NotFound(new { message = "Media asset not found." });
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