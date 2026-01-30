using System;
using System.Collections.Generic;

namespace MovieApp.Domain.DTO
{
    public class WatchlistDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<WatchlistItemDTO>? Items { get; set; }
    }

    public class CreateWatchlistRequestDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class UpdateWatchlistRequestDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class WatchlistItemDTO
    {
        public Guid Id { get; set; }
        public Guid MovieId { get; set; }
        public MovieDTO? Movie { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; }
    }

    public class AddMovieToWatchlistRequestDTO
    {
        public Guid MovieId { get; set; }
    }

    public class UpdateWatchlistItemRequestDTO
    {
        public string Status { get; set; } = string.Empty; // "Planned" or "Watched"
    }
}
