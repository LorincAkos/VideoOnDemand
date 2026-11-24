using Application.DTOs.Catalog;
using Application.DTOs.Movie;
using Application.DTOs.Page;
using Application.Interfaces.Services;
using Domain.Enums;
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
        public async Task<ActionResult> GetById(int id, CancellationToken ct)
        {
            MovieDto? result = await movieService.GetAsync(id, ct);
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{mediaAssetId}")]
        public async Task<ActionResult> GetByMediaAssetId(int mediaAssetId, CancellationToken ct)
        {
            MovieDto? result = await movieService.GetByMediaAssetIdAsync(mediaAssetId, ct);
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> GetRange(MovieSearchDto movieSearch, CancellationToken ct)
        {
            PagedResultDto<CatalogDto> result = await movieService.GetRangeAsync(movieSearch, ct);
            return Ok(result);
        }


        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult> GetList(MovieSearchDto movieSearch, CancellationToken ct)
        {
            List<MovieListDto> result = await movieService.GetListAsync(movieSearch, ct);
            return Ok(result);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult> Add(MovieAddDto dto, CancellationToken ct)
        {
            await movieService.AddAsync(dto, ct);
            return Ok();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] MovieUpdateDto dto, CancellationToken ct)
        {
            bool result = await movieService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            bool result = await movieService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
