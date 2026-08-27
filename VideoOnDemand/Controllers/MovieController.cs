using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoOnDemand.Models.DTOs;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MovieController(IMovieService movieService) : ControllerBase
    {
        [HttpGet]
        public ActionResult GetById(int id)
        {
            MovieDto? movie = movieService.Get(id);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpPost]
        public ActionResult GetRange(MovieSearchDto movieSearchDto)
        {
            List<MovieCatalogDto>? movies = movieService.GetRange(movieSearchDto);

            return Ok(movies);
        }

    }
}
