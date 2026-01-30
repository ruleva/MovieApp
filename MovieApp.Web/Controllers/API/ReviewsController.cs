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
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
        }

        [HttpPost("movies/{movieId}")]
        public ActionResult<ReviewDTO> CreateReview(Guid movieId, [FromBody] CreateReviewRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var review = _reviewService.CreateReview(GetUserId(), movieId, request);
                return CreatedAtAction(nameof(GetReview), new { reviewId = review.Id }, review);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("movies/{movieId}")]
        public ActionResult<List<ReviewDTO>> GetMovieReviews(Guid movieId)
        {
            var reviews = _reviewService.GetMovieReviews(movieId);
            return Ok(reviews);
        }

        [HttpGet("{reviewId}")]
        public ActionResult<ReviewDTO> GetReview(Guid reviewId)
        {
            var review = _reviewService.GetReviewById(reviewId);
            if (review == null)
            {
                return NotFound();
            }

            return Ok(review);
        }

        [HttpPut("{reviewId}")]
        public ActionResult<ReviewDTO> UpdateReview(Guid reviewId, [FromBody] UpdateReviewRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var review = _reviewService.UpdateReview(reviewId, GetUserId(), request);
            if (review == null)
            {
                return NotFound();
            }

            return Ok(review);
        }

        [HttpDelete("{reviewId}")]
        public ActionResult DeleteReview(Guid reviewId)
        {
            var deleted = _reviewService.DeleteReview(reviewId, GetUserId());
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
