using MovieApp.Domain.DTO;

namespace MovieApp.Service.Interface
{
    public interface ITmdbClient
    {
        Task<List<MovieSearchResultDTO>> SearchMoviesAsync(string query);
        Task<MovieSearchResultDTO?> GetMovieDetailsAsync(string externalId);
    }
}
