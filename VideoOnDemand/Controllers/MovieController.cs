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
        [HttpGet("{id}")]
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

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] MovieUpdateDto dto) 
        {
            bool result = await movieService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await movieService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
