using Application.DTOs.Catalog;
using Application.DTOs.Page;
using Application.DTOs.Series;
using Application.Interfaces.Services;
using Domain.Enums;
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
        public async Task<ActionResult> GetById(int id, CancellationToken ct)
        {
            SeriesDto? result = await seriesService.GetAsync(id, ct);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> GetRange(SeriesSearchDto seriesSearch, CancellationToken ct)
        {
            PagedResultDto<CatalogDto> result = await seriesService.GetRangeAsync(seriesSearch, ct);
            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult> GetList(SeriesSearchDto seriesSearch, CancellationToken ct)
        {
            PagedResultDto<SeriesListDto> result = await seriesService.GetListAsync(seriesSearch, ct);
            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult> Add(SeriesAddDto dto, CancellationToken ct)
        {
            await seriesService.AddAsync(dto, ct);
            return Ok();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] SeriesUpdateDto dto, CancellationToken ct)
        {
            bool result = await seriesService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            bool result = await seriesService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
