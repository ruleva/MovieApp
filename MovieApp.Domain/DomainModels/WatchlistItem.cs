using System;

namespace MovieApp.Domain.DomainModels
{
    public class WatchlistItem : BaseEntity
    {
        public Guid WatchlistId { get; set; }
        public Guid MovieId { get; set; }
        public WatchStatus Status { get; set; } = WatchStatus.Planned;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Watchlist? Watchlist { get; set; }
        public virtual Movie? Movie { get; set; }
    }
}
