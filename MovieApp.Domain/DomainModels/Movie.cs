using System;
using System.Collections.Generic;

namespace MovieApp.Domain.DomainModels
{
    public class Movie : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
        public double AverageRating { get; set; }

        // Navigation properties
        public virtual ICollection<WatchlistItem>? WatchlistItems { get; set; }
        public virtual ICollection<Review>? Reviews { get; set; }
    }
}
