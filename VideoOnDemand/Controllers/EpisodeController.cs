using Application.DTOs.Episode;
using Application.Interfaces.Services;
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
        public async Task<IActionResult> GetById(int id)
        {
            EpisodeDto? result = await episodeService.GetByIdAsync(id);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{seasonId}")]
        public async Task<IActionResult> GetRangeBySeasonId(int seasonId)
        {
            List<EpisodeDto> result = await episodeService.GetRangeBySeasonIdAsync(seasonId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{seasonId}")]
        public async Task<ActionResult> Add(int seasonId, EpisodeAddDto dto)
        {
            bool result = await episodeService.AddAsync(seasonId, dto);
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] EpisodeUpdateDto dto)
        {
            bool result = await episodeService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await episodeService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
