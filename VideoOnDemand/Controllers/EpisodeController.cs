using Application.DTOs.Episode;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EpisodeController(IEpisodeService episodeService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            EpisodeDto? result = await episodeService.GetByIdAsync(id, ct);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{seasonId}")]
        public async Task<IActionResult> GetRangeBySeasonId(int seasonId, CancellationToken ct)
        {
            List<EpisodeDto> result = await episodeService.GetRangeBySeasonIdAsync(seasonId, ct);
            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost("{seasonId}")]
        public async Task<ActionResult> Add(int seasonId, EpisodeAddDto dto, CancellationToken ct)
        {
            bool result = await episodeService.AddAsync(seasonId, dto, ct);
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] EpisodeUpdateDto dto, CancellationToken ct)
        {
            bool result = await episodeService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            bool result = await episodeService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
