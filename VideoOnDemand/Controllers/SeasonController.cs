using Application.DTOs.Season;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SeasonController(ISeasonService seasonService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            SeasonDto? result = await seasonService.GetByIdAsync(id);

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{seriesId}")]
        public async Task<ActionResult> GetRangeBySeriesId(int seriesId)
        {
            List<SeasonDto> result = await seasonService.GetRangeBySeriesIdAsync(seriesId);

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{seriesId}")]
        public async Task<ActionResult> Add(int seriesId,SeasonAddDto dto)
        {
            bool result = await seasonService.AddAsync(seriesId, dto);
            if (!result) 
            {
                return NotFound();
            }

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SeasonUpdateDto dto)
        {
            bool result = await seasonService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await seasonService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
