using System;
using System.Collections.Generic;
using MovieApp.Domain.Identity;

namespace MovieApp.Domain.DomainModels
{
    public class Watchlist : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual MovieAppApplicationUser? User { get; set; }
        public virtual ICollection<WatchlistItem>? WatchlistItems { get; set; }
    }
}
