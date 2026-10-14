using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs.Season;
using VideoOnDemand.Models.DTOs.Series;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SeasonController(ISeasonService seasonService) : ControllerBase
    {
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

        [HttpGet("{seriesId}")]
        public async Task<ActionResult> GetRangeBySeriesId(int seriesId)
        {
            List<SeasonDto> result = await seasonService.GetRangeBySeriesIdAsync(seriesId);

            return Ok(result);
        }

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

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SeasonUpdateDto dto)
        {
            bool result = await seasonService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await seasonService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
