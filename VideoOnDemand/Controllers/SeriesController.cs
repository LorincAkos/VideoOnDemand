using Application.DTOs.Series;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SeriesController(ISeriesService seriesService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            SeriesDto? result = await seriesService.GetAsync(id);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult> GetRange(SeriesSearchDto seriesSearchDto)
        {
            List<SeriesDto> result = await seriesService.GetRangeAsync(seriesSearchDto);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetList(SeriesSearchDto seriesSearchDto)
        {
            List<SeriesListDto> result = await seriesService.GetListAsync(seriesSearchDto);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Add(SeriesAddDto dto)
        {
            await seriesService.AddAsync(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SeriesUpdateDto dto)
        {
            bool result = await seriesService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await seriesService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
