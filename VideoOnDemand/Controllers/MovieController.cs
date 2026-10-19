using Application.DTOs.Movie;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MovieController(IMovieService movieService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            MovieDto? result = await movieService.GetAsync(id);
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetRange(MovieSearchDto movieSearchDto)
        {
            List<MovieDto> result = await movieService.GetRangeAsync(movieSearchDto);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetList(MovieSearchDto movieSearchDto)
        {
            List<MovieListDto> result = await movieService.GetListAsync(movieSearchDto);
            return Ok(result);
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
