using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GenreContoller(IGenreService genreService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> GetRange()
        {
            List<GenreDto> genres = await genreService.GetRangeAsync();

            return Ok(genres);
        }

        [HttpPost]
        public async Task<ActionResult> Add(GenreDto genreDto)
        {
            await genreService.AddAsync(genreDto);
            return Ok();
        }

    }
}
