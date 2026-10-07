using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs.Series;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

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
        [HttpGet]
        public async Task<ActionResult> GetRange()
        {
            List<SeriesDto> result = await seriesService.GetRangeAsync();
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Add(SeriesAddDto dto)
        {
            await seriesService.AddAsync(dto);
            return Ok();
        }
    }
}
