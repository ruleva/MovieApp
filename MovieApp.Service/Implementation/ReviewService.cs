using MovieApp.Domain.DomainModels;
using MovieApp.Domain.DTO;
using MovieApp.Repository;
using MovieApp.Service.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace MovieApp.Service.Implementation
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _reviewRepository;
        private readonly IRepository<Movie> _movieRepository;

        public ReviewService(
            IRepository<Review> reviewRepository,
            IRepository<Movie> movieRepository)
        {
            _reviewRepository = reviewRepository;
            _movieRepository = movieRepository;
        }

        public ReviewDTO CreateReview(string userId, Guid movieId, CreateReviewRequestDTO request)
        {
            if (request.Rating < 1 || request.Rating > 10)
            {
                throw new ArgumentException("Rating must be between 1 and 10");
            }

            // Verify movie exists
            var movie = _movieRepository.Get(
                selector: x => x,
                predicate: x => x.Id == movieId);

            if (movie == null)
            {
                throw new ArgumentException("Movie not found");
            }

            // Check if user already reviewed this movie
            var existingReview = _reviewRepository.Get(
                selector: x => x,
                predicate: x => x.UserId == userId && x.MovieId == movieId);

            if (existingReview != null)
            {
                throw new InvalidOperationException("User has already reviewed this movie");
            }

            var review = new Review
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                MovieId = movieId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAt = DateTime.UtcNow
            };

            var saved = _reviewRepository.Insert(review);
            return MapToDTO(saved);
        }

        public List<ReviewDTO> GetMovieReviews(Guid movieId)
        {
            var reviews = _reviewRepository.GetAll(
                selector: x => x,
                predicate: x => x.MovieId == movieId,
                include: x => x.Include(r => r.User!),
                orderBy: x => x.OrderByDescending(r => r.CreatedAt));

            return reviews.Select(MapToDTO).ToList();
        }

        public ReviewDTO? GetReviewById(Guid reviewId)
        {
            var review = _reviewRepository.Get(
                selector: x => x,
                predicate: x => x.Id == reviewId,
                include: x => x.Include(r => r.User!));

            return review != null ? MapToDTO(review) : null;
        }

        public ReviewDTO? UpdateReview(Guid reviewId, string userId, UpdateReviewRequestDTO request)
        {
            if (request.Rating < 1 || request.Rating > 10)
            {
                return null;
            }

            var review = _reviewRepository.Get(
                selector: x => x,
                predicate: x => x.Id == reviewId && x.UserId == userId);

            if (review == null)
            {
                return null;
            }

            review.Rating = request.Rating;
            review.Comment = request.Comment;

            var updated = _reviewRepository.Update(review);
            return MapToDTO(updated);
        }

        public bool DeleteReview(Guid reviewId, string userId)
        {
            var review = _reviewRepository.Get(
                selector: x => x,
                predicate: x => x.Id == reviewId && x.UserId == userId);

            if (review == null)
            {
                return false;
            }

            _reviewRepository.Delete(review);
            return true;
        }

        private ReviewDTO MapToDTO(Review review)
        {
            return new ReviewDTO
            {
                Id = review.Id,
                UserId = review.UserId,
                UserName = review.User?.UserName,
                MovieId = review.MovieId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }
    }
}
