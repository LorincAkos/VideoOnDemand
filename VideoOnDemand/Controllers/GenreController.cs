using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs.Episode;
using VideoOnDemand.Models.DTOs.Genre;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GenreController(IGenreService genreService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> GetRange()
        {
            List<GenreDto> result = await genreService.GetRangeAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Add(GenreEditDto dto)
        {
            await genreService.AddAsync(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] GenreEditDto dto)
        {
            bool result = await genreService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            bool result = await genreService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
