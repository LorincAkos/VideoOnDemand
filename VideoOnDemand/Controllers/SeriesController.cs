using Application.DTOs.Catalog;
using Application.DTOs.Page;
using Application.DTOs.Series;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SeriesController(ISeriesService seriesService) : ControllerBase
    {
        [AllowAnonymous]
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

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> GetRange(SeriesSearchDto seriesSearchDto)
        {
            PagedResultDto<CatalogDto> result = await seriesService.GetRangeAsync(seriesSearchDto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> GetList(SeriesSearchDto seriesSearchDto)
        {
            List<SeriesListDto> result = await seriesService.GetListAsync(seriesSearchDto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> Add(SeriesAddDto dto)
        {
            await seriesService.AddAsync(dto);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SeriesUpdateDto dto)
        {
            bool result = await seriesService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await seriesService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
