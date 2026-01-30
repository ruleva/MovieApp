namespace MovieApp.Domain.DTO
{
    public class MovieDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
        public double AverageRating { get; set; }
    }

    public class MovieSearchResultDTO
    {
        public int ExternalId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime? ReleaseDate { get; set; }
        public string? PosterPath { get; set; }
        public string? Overview { get; set; }
        public List<string>? Genres { get; set; }
        public int? Runtime { get; set; }
        public double VoteAverage { get; set; }
        public int VoteCount { get; set; }
    }

    public class ImportMovieRequestDTO
    {
        public string ExternalId { get; set; } = string.Empty;
    }

    public class CreateMovieRequestDTO
    {
        public string Title { get; set; } = string.Empty;
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
        public double AverageRating { get; set; }
    }

    public class UpdateMovieRequestDTO
    {
        public string Title { get; set; } = string.Empty;
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
        public double AverageRating { get; set; }
    }
}
