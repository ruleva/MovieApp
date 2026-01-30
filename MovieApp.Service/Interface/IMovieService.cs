using MovieApp.Domain.DomainModels;
using MovieApp.Domain.DTO;

namespace MovieApp.Service.Interface
{
    public interface IMovieService
    {
        Task<List<MovieSearchResultDTO>> SearchMoviesAsync(string query);
        Task<MovieDTO?> ImportMovieAsync(string externalId);
        MovieDTO CreateMovie(CreateMovieRequestDTO request);
        MovieDTO? GetMovieById(Guid id);
        List<MovieDTO> GetAllMovies();
        MovieDTO? UpdateMovie(Guid id, UpdateMovieRequestDTO request);
        bool DeleteMovie(Guid id);
    }
}
