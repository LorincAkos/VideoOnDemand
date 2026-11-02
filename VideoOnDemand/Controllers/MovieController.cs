using Application.DTOs.Catalog;
using Application.DTOs.Movie;
using Application.DTOs.Page;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MovieController(IMovieService movieService) : ControllerBase
    {
        [AllowAnonymous]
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

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> GetRange(MovieSearchDto movieSearchDto)
        {
            PagedResultDto<CatalogDto> result = await movieService.GetRangeAsync(movieSearchDto);
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> GetList(MovieSearchDto movieSearchDto)
        {
            List<MovieListDto> result = await movieService.GetListAsync(movieSearchDto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> Add(MovieAddDto dto)
        {
            await movieService.AddAsync(dto);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] MovieUpdateDto dto) 
        {
            bool result = await movieService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await movieService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
