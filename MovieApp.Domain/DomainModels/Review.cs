using System;
using MovieApp.Domain.Identity;

namespace MovieApp.Domain.DomainModels
{
    public class Review : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public Guid MovieId { get; set; }
        public int Rating { get; set; } // 1-10
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual MovieAppApplicationUser? User { get; set; }
        public virtual Movie? Movie { get; set; }
    }
}
