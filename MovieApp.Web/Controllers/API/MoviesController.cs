using MovieApp.Domain.DTO;
using MovieApp.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MovieApp.Web.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<MovieSearchResultDTO>>> SearchMovies([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Query parameter is required");
            }

            try
            {
                var results = await _movieService.SearchMoviesAsync(query);
                return Ok(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("import/{externalId}")]
        public async Task<ActionResult<MovieDTO>> ImportMovie(string externalId)
        {
            if (string.IsNullOrWhiteSpace(externalId))
            {
                return BadRequest("External ID is required");
            }

            try
            {
                var movie = await _movieService.ImportMovieAsync(externalId);
                if (movie == null)
                {
                    return NotFound("Movie not found in external API");
                }

                return Ok(movie);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult<MovieDTO> CreateMovie([FromBody] CreateMovieRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var movie = _movieService.CreateMovie(request);
                return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<MovieDTO> GetMovie(Guid id)
        {
            var movie = _movieService.GetMovieById(id);
            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpGet("library")]
        public ActionResult<List<MovieDTO>> GetLibrary()
        {
            var movies = _movieService.GetAllMovies();
            return Ok(movies);
        }

        [HttpPut("{id}")]
        public ActionResult<MovieDTO> UpdateMovie(Guid id, [FromBody] UpdateMovieRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var movie = _movieService.UpdateMovie(id, request);
            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteMovie(Guid id)
        {
            var deleted = _movieService.DeleteMovie(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
