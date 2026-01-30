using MovieApp.Domain.DomainModels;
using MovieApp.Domain.DTO;
using MovieApp.Repository;
using MovieApp.Service.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace MovieApp.Service.Implementation
{
    public class MovieService : IMovieService
    {
        private readonly IRepository<Movie> _movieRepository;
        private readonly ITmdbClient _tmdbClient;

        public MovieService(IRepository<Movie> movieRepository, ITmdbClient tmdbClient)
        {
            _movieRepository = movieRepository;
            _tmdbClient = tmdbClient;
        }

        public async Task<List<MovieSearchResultDTO>> SearchMoviesAsync(string query)
        {
            return await _tmdbClient.SearchMoviesAsync(query);
        }

        public async Task<MovieDTO?> ImportMovieAsync(string externalId)
        {
            // Fetch from TMDb API
            var tmdbMovie = await _tmdbClient.GetMovieDetailsAsync(externalId);
            if (tmdbMovie == null)
            {
                return null;
            }

            // Transform and save
            var movie = new Movie
            {
                Id = Guid.NewGuid(),
                Title = tmdbMovie.Title,
                Overview = tmdbMovie.Overview,
                ReleaseDate = tmdbMovie.ReleaseDate,
                Genres = tmdbMovie.Genres ?? new List<string>(),
                AverageRating = tmdbMovie.VoteAverage
            };

            var savedMovie = _movieRepository.Insert(movie);
            return MapToDTO(savedMovie);
        }

        public MovieDTO CreateMovie(CreateMovieRequestDTO request)
        {
            var movie = new Movie
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Overview = request.Overview,
                ReleaseDate = request.ReleaseDate,
                Genres = request.Genres ?? new List<string>(),
                AverageRating = request.AverageRating
            };

            var savedMovie = _movieRepository.Insert(movie);
            return MapToDTO(savedMovie);
        }

        public MovieDTO? GetMovieById(Guid id)
        {
            var movie = _movieRepository.Get(
                selector: x => x,
                predicate: x => x.Id == id);

            return movie != null ? MapToDTO(movie) : null;
        }

        public List<MovieDTO> GetAllMovies()
        {
            var movies = _movieRepository.GetAll(selector: x => x).ToList();
            return movies.Select(MapToDTO).ToList();
        }

        public MovieDTO? UpdateMovie(Guid id, UpdateMovieRequestDTO request)
        {
            var movie = _movieRepository.Get(
                selector: x => x,
                predicate: x => x.Id == id);

            if (movie == null)
            {
                return null;
            }

            movie.Title = request.Title;
            movie.Overview = request.Overview;
            movie.ReleaseDate = request.ReleaseDate;
            movie.Genres = request.Genres ?? new List<string>();
            movie.AverageRating = request.AverageRating;

            var updated = _movieRepository.Update(movie);
            return MapToDTO(updated);
        }

        public bool DeleteMovie(Guid id)
        {
            var movie = _movieRepository.Get(
                selector: x => x,
                predicate: x => x.Id == id);

            if (movie == null)
            {
                return false;
            }

            _movieRepository.Delete(movie);
            return true;
        }

        private MovieDTO MapToDTO(Movie movie)
        {
            return new MovieDTO
            {
                Id = movie.Id,
                Title = movie.Title,
                Overview = movie.Overview,
                ReleaseDate = movie.ReleaseDate,
                Genres = movie.Genres ?? new List<string>(),
                AverageRating = movie.AverageRating
            };
        }
    }
}
