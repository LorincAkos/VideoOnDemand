using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EpisodeController(IEpisodeService episodeService) : ControllerBase
    {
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

        [HttpGet("{seasonId}")]
        public async Task<IActionResult> GetRangeBySeasonId(int seasonId)
        {
            List<EpisodeDto> result = await episodeService.GetRangeBySeasonIdAsync(seasonId);
            return Ok(result);
        }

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

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] EpisodeUpdateDto dto)
        {
            bool result = await episodeService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await episodeService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
