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
    public class WatchlistsController : ControllerBase
    {
        private readonly IWatchlistService _watchlistService;

        public WatchlistsController(IWatchlistService watchlistService)
        {
            _watchlistService = watchlistService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
        }

        [HttpPost]
        public ActionResult<WatchlistDTO> CreateWatchlist([FromBody] CreateWatchlistRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var watchlist = _watchlistService.CreateWatchlist(GetUserId(), request);
                return CreatedAtAction(nameof(GetWatchlist), new { id = watchlist.Id }, watchlist);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet]
        public ActionResult<List<WatchlistDTO>> GetWatchlists()
        {
            var watchlists = _watchlistService.GetUserWatchlists(GetUserId());
            return Ok(watchlists);
        }

        [HttpGet("{id}")]
        public ActionResult<WatchlistDTO> GetWatchlist(Guid id)
        {
            var watchlist = _watchlistService.GetWatchlistById(id, GetUserId());
            if (watchlist == null)
            {
                return NotFound();
            }

            return Ok(watchlist);
        }

        [HttpPut("{id}")]
        public ActionResult<WatchlistDTO> UpdateWatchlist(Guid id, [FromBody] UpdateWatchlistRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var watchlist = _watchlistService.UpdateWatchlist(id, GetUserId(), request);
            if (watchlist == null)
            {
                return NotFound();
            }

            return Ok(watchlist);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteWatchlist(Guid id)
        {
            var deleted = _watchlistService.DeleteWatchlist(id, GetUserId());
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost("{id}/items")]
        public ActionResult<WatchlistItemDTO> AddMovieToWatchlist(Guid id, [FromBody] AddMovieToWatchlistRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var item = _watchlistService.AddMovieToWatchlist(id, request.MovieId, GetUserId());
            if (item == null)
            {
                return NotFound("Watchlist or movie not found");
            }

            return Ok(item);
        }

        [HttpDelete("{id}/items/{movieId}")]
        public ActionResult RemoveMovieFromWatchlist(Guid id, Guid movieId)
        {
            var removed = _watchlistService.RemoveMovieFromWatchlist(id, movieId, GetUserId());
            if (!removed)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("{id}/items")]
        public ActionResult<List<WatchlistItemDTO>> GetWatchlistItems(Guid id)
        {
            var items = _watchlistService.GetWatchlistItems(id, GetUserId());
            return Ok(items);
        }

        [HttpGet("{id}/items/{itemId}")]
        public ActionResult<WatchlistItemDTO> GetWatchlistItem(Guid id, Guid itemId)
        {
            var item = _watchlistService.GetWatchlistItemById(id, itemId, GetUserId());
            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPut("{id}/items/{itemId}")]
        public ActionResult<WatchlistItemDTO> UpdateWatchlistItem(Guid id, Guid itemId, [FromBody] UpdateWatchlistItemRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var item = _watchlistService.UpdateWatchlistItem(id, itemId, GetUserId(), request);
            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPost("{id}/items/{movieId}/mark-watched")]
        public ActionResult MarkMovieAsWatched(Guid id, Guid movieId)
        {
            var marked = _watchlistService.MarkMovieAsWatched(id, movieId, GetUserId());
            if (!marked)
            {
                return NotFound();
            }

            return Ok(new { message = "Movie marked as watched" });
        }

    }
}
