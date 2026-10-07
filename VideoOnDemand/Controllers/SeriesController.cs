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
            SeriesDto? seriesDto = await seriesService.GetAsync(id);
            if (seriesDto is null)
            {
                return NotFound();
            }

            return Ok(seriesDto);
        }

        [HttpPost]
        public async Task<ActionResult> Add(SeriesAddDto dto)
        {
            await seriesService.AddAsync(dto);
            return Ok();
        }
    }
}
