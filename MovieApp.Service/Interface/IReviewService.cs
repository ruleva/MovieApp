using MovieApp.Domain.DTO;

namespace MovieApp.Service.Interface
{
    public interface IReviewService
    {
        ReviewDTO CreateReview(string userId, Guid movieId, CreateReviewRequestDTO request);
        List<ReviewDTO> GetMovieReviews(Guid movieId);
        ReviewDTO? GetReviewById(Guid reviewId);
        ReviewDTO? UpdateReview(Guid reviewId, string userId, UpdateReviewRequestDTO request);
        bool DeleteReview(Guid reviewId, string userId);
    }
}
