using MovieApp.Domain.DTO;
using MovieApp.Service.Interface;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace MovieApp.Service.Implementation
{
    public class TmdbClient : ITmdbClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl = "https://api.themoviedb.org/3";
        private readonly string _imageBaseUrl = "https://image.tmdb.org/t/p/w500";

        public TmdbClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Tmdb:ApiKey"] ?? throw new InvalidOperationException("Tmdb:ApiKey not configured");
            _httpClient.BaseAddress = new Uri(_baseUrl);
        }

        public async Task<List<MovieSearchResultDTO>> SearchMoviesAsync(string query)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(query)}");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(content);
                var results = jsonDoc.RootElement.GetProperty("results");

                var movies = new List<MovieSearchResultDTO>();

                foreach (var result in results.EnumerateArray())
                {
                    var movie = new MovieSearchResultDTO
                    {
                        ExternalId = result.GetProperty("id").GetInt32(),
                        Title = result.GetProperty("title").GetString() ?? string.Empty,
                        Overview = result.GetProperty("overview").GetString(),
                        PosterPath = result.TryGetProperty("poster_path", out var posterPath) && posterPath.ValueKind != JsonValueKind.Null
                            ? _imageBaseUrl + posterPath.GetString()
                            : null,
                        VoteAverage = result.TryGetProperty("vote_average", out var voteAvg) ? voteAvg.GetDouble() : 0,
                        VoteCount = result.TryGetProperty("vote_count", out var voteCnt) ? voteCnt.GetInt32() : 0
                    };

                    if (result.TryGetProperty("release_date", out var releaseDate) && releaseDate.ValueKind != JsonValueKind.Null)
                    {
                        if (DateTime.TryParse(releaseDate.GetString(), out var date))
                        {
                            movie.ReleaseDate = date;
                        }
                    }

                    movies.Add(movie);
                }

                return movies;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching movies: {ex.Message}", ex);
            }
        }

        public async Task<MovieSearchResultDTO?> GetMovieDetailsAsync(string externalId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/movie/{externalId}?api_key={_apiKey}");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonDocument.Parse(content).RootElement;

                var movie = new MovieSearchResultDTO
                {
                    ExternalId = result.GetProperty("id").GetInt32(),
                    Title = result.GetProperty("title").GetString() ?? string.Empty,
                    Overview = result.GetProperty("overview").GetString(),
                    Runtime = result.TryGetProperty("runtime", out var runtime) && runtime.ValueKind != JsonValueKind.Null
                        ? runtime.GetInt32()
                        : null,
                    VoteAverage = result.TryGetProperty("vote_average", out var voteAvg) ? voteAvg.GetDouble() : 0,
                    VoteCount = result.TryGetProperty("vote_count", out var voteCnt) ? voteCnt.GetInt32() : 0
                };

                if (result.TryGetProperty("poster_path", out var posterPath) && posterPath.ValueKind != JsonValueKind.Null)
                {
                    movie.PosterPath = _imageBaseUrl + posterPath.GetString();
                }

                if (result.TryGetProperty("release_date", out var releaseDate) && releaseDate.ValueKind != JsonValueKind.Null)
                {
                    if (DateTime.TryParse(releaseDate.GetString(), out var date))
                    {
                        movie.ReleaseDate = date;
                    }
                }

                if (result.TryGetProperty("genres", out var genres) && genres.ValueKind == JsonValueKind.Array)
                {
                    movie.Genres = genres.EnumerateArray()
                        .Select(g => g.GetProperty("name").GetString() ?? string.Empty)
                        .ToList();
                }

                return movie;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting movie details: {ex.Message}", ex);
            }
        }
    }
}
