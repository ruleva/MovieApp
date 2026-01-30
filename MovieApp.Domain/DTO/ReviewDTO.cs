using System;

namespace MovieApp.Domain.DTO
{
    public class ReviewDTO
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public Guid MovieId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateReviewRequestDTO
    {
        public int Rating { get; set; } // 1-10
        public string? Comment { get; set; }
    }

    public class UpdateReviewRequestDTO
    {
        public int Rating { get; set; } // 1-10
        public string? Comment { get; set; }
    }
}
