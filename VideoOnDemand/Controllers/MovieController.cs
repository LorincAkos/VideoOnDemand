using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs.Movie;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MovieController(IMovieService movieService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> GetById(int id)
        {
            MovieDto? movie = await movieService.GetAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpPost]
        public async Task<ActionResult> GetRange(MovieSearchDto movieSearchDto)
        {
            List<MovieDto> movies = await movieService.GetRangeAsync(movieSearchDto);
            
            return Ok(movies);
        }

        [HttpPost]
        public async Task<ActionResult> Add(MovieAddDto dto)
        {
            await movieService.AddAsync(dto);
            return Ok();
        }
    }
}
