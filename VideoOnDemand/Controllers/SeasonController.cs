using Application.DTOs.Season;
using Application.Interfaces.Services;
using Domain.Enums;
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
        public async Task<ActionResult> GetById(int id, CancellationToken ct)
        {
            SeasonDto? result = await seasonService.GetByIdAsync(id, ct);

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{seriesId}")]
        public async Task<ActionResult> GetRangeBySeriesId(int seriesId, CancellationToken ct)
        {
            List<SeasonDto> result = await seasonService.GetRangeBySeriesIdAsync(seriesId, ct);

            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost("{seriesId}")]
        public async Task<ActionResult> Add(int seriesId, SeasonAddDto dto, CancellationToken ct)
        {
            bool result = await seasonService.AddAsync(seriesId, dto, ct);
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SeasonUpdateDto dto, CancellationToken ct)
        {
            bool result = await seasonService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            bool result = await seasonService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
