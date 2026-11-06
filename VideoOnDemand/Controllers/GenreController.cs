using Application.DTOs.Genre;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GenreController(IGenreService genreService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetRange(CancellationToken ct)
        {
            List<GenreDto> result = await genreService.GetRangeAsync(ct);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id, CancellationToken ct)
        {
            GenreDto? result = await genreService.GetAsync(id, ct);
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult> Add(GenreEditDto dto, CancellationToken ct)
        {
            await genreService.AddAsync(dto, ct);
            return Ok();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] GenreEditDto dto, CancellationToken ct)
        {
            bool result = await genreService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            bool result = await genreService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
