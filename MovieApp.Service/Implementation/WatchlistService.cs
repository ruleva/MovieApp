using MovieApp.Domain.DomainModels;
using MovieApp.Domain.DTO;
using MovieApp.Repository;
using MovieApp.Service.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace MovieApp.Service.Implementation
{
    public class WatchlistService : IWatchlistService
    {
        private readonly IRepository<Watchlist> _watchlistRepository;
        private readonly IRepository<WatchlistItem> _watchlistItemRepository;
        private readonly IRepository<Movie> _movieRepository;

        public WatchlistService(
            IRepository<Watchlist> watchlistRepository,
            IRepository<WatchlistItem> watchlistItemRepository,
            IRepository<Movie> movieRepository)
        {
            _watchlistRepository = watchlistRepository;
            _watchlistItemRepository = watchlistItemRepository;
            _movieRepository = movieRepository;
        }

        public WatchlistDTO CreateWatchlist(string userId, CreateWatchlistRequestDTO request)
        {
            var watchlist = new Watchlist
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            var saved = _watchlistRepository.Insert(watchlist);
            return MapToDTO(saved);
        }

        public List<WatchlistDTO> GetUserWatchlists(string userId)
        {
            var watchlists = _watchlistRepository.GetAll(
                selector: x => x,
                predicate: x => x.UserId == userId,
                orderBy: x => x.OrderByDescending(w => w.CreatedAt),
                include: x => x.Include(w => w.WatchlistItems!).ThenInclude(i => i.Movie!));

            return watchlists.Select(MapToDTO).ToList();
        }

        public WatchlistDTO? GetWatchlistById(Guid id, string userId)
        {
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == id && x.UserId == userId,
                include: x => x.Include(w => w.WatchlistItems!).ThenInclude(i => i.Movie!));

            return watchlist != null ? MapToDTO(watchlist) : null;
        }

        public WatchlistDTO? UpdateWatchlist(Guid id, string userId, UpdateWatchlistRequestDTO request)
        {
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == id && x.UserId == userId);

            if (watchlist == null)
            {
                return null;
            }

            watchlist.Name = request.Name;
            watchlist.Description = request.Description;

            var updated = _watchlistRepository.Update(watchlist);
            return MapToDTO(updated);
        }

        public bool DeleteWatchlist(Guid id, string userId)
        {
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == id && x.UserId == userId);

            if (watchlist == null)
            {
                return false;
            }

            _watchlistRepository.Delete(watchlist);
            return true;
        }

        public WatchlistItemDTO? AddMovieToWatchlist(Guid watchlistId, Guid movieId, string userId)
        {
            // Verify watchlist belongs to user
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == watchlistId && x.UserId == userId);

            if (watchlist == null)
            {
                return null;
            }

            // Verify movie exists
            var movie = _movieRepository.Get(
                selector: x => x,
                predicate: x => x.Id == movieId);

            if (movie == null)
            {
                return null;
            }

            // Check if already in watchlist
            var existing = _watchlistItemRepository.Get(
                selector: x => x,
                predicate: x => x.WatchlistId == watchlistId && x.MovieId == movieId);

            if (existing != null)
            {
                return MapItemToDTO(existing);
            }

            var item = new WatchlistItem
            {
                Id = Guid.NewGuid(),
                WatchlistId = watchlistId,
                MovieId = movieId,
                Status = WatchStatus.Planned,
                AddedAt = DateTime.UtcNow
            };

            var saved = _watchlistItemRepository.Insert(item);
            return MapItemToDTO(saved);
        }

        public bool RemoveMovieFromWatchlist(Guid watchlistId, Guid movieId, string userId)
        {
            // Verify watchlist belongs to user
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == watchlistId && x.UserId == userId);

            if (watchlist == null)
            {
                return false;
            }

            var item = _watchlistItemRepository.Get(
                selector: x => x,
                predicate: x => x.WatchlistId == watchlistId && x.MovieId == movieId);

            if (item == null)
            {
                return false;
            }

            _watchlistItemRepository.Delete(item);
            return true;
        }

        public List<WatchlistItemDTO> GetWatchlistItems(Guid watchlistId, string userId)
        {
            // Verify watchlist belongs to user
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == watchlistId && x.UserId == userId);

            if (watchlist == null)
            {
                return new List<WatchlistItemDTO>();
            }

            var items = _watchlistItemRepository.GetAll(
                selector: x => x,
                predicate: x => x.WatchlistId == watchlistId,
                include: x => x.Include(i => i.Movie!),
                orderBy: x => x.OrderByDescending(i => i.AddedAt));

            return items.Select(MapItemToDTO).ToList();
        }

        public WatchlistItemDTO? GetWatchlistItemById(Guid watchlistId, Guid itemId, string userId)
        {
            // Verify watchlist belongs to user
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == watchlistId && x.UserId == userId);

            if (watchlist == null)
            {
                return null;
            }

            var item = _watchlistItemRepository.Get(
                selector: x => x,
                predicate: x => x.Id == itemId && x.WatchlistId == watchlistId,
                include: x => x.Include(i => i.Movie!));

            return item != null ? MapItemToDTO(item) : null;
        }

        public WatchlistItemDTO? UpdateWatchlistItem(Guid watchlistId, Guid itemId, string userId, UpdateWatchlistItemRequestDTO request)
        {
            // Verify watchlist belongs to user
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == watchlistId && x.UserId == userId);

            if (watchlist == null)
            {
                return null;
            }

            var item = _watchlistItemRepository.Get(
                selector: x => x,
                predicate: x => x.Id == itemId && x.WatchlistId == watchlistId);

            if (item == null)
            {
                return null;
            }

            // Update status
            if (Enum.TryParse<WatchStatus>(request.Status, out var status))
            {
                item.Status = status;
            }
            else
            {
                return null; // Invalid status
            }

            var updated = _watchlistItemRepository.Update(item);
            return MapItemToDTO(updated);
        }

        public bool MarkMovieAsWatched(Guid watchlistId, Guid movieId, string userId)
        {
            // Verify watchlist belongs to user
            var watchlist = _watchlistRepository.Get(
                selector: x => x,
                predicate: x => x.Id == watchlistId && x.UserId == userId);

            if (watchlist == null)
            {
                return false;
            }

            var item = _watchlistItemRepository.Get(
                selector: x => x,
                predicate: x => x.WatchlistId == watchlistId && x.MovieId == movieId);

            if (item == null)
            {
                return false;
            }

            item.Status = WatchStatus.Watched;
            _watchlistItemRepository.Update(item);
            return true;
        }

        private WatchlistDTO MapToDTO(Watchlist watchlist)
        {
            var items = watchlist.WatchlistItems != null
                ? watchlist.WatchlistItems.Select(MapItemToDTO).ToList()
                : new List<WatchlistItemDTO>();

            return new WatchlistDTO
            {
                Id = watchlist.Id,
                Name = watchlist.Name,
                Description = watchlist.Description,
                CreatedAt = watchlist.CreatedAt,
                Items = items
            };
        }

        private WatchlistItemDTO MapItemToDTO(WatchlistItem item)
        {
            var movie = item.Movie != null
                ? new MovieDTO
                {
                    Id = item.Movie.Id,
                    Title = item.Movie.Title,
                    Overview = item.Movie.Overview,
                    ReleaseDate = item.Movie.ReleaseDate,
                    Genres = item.Movie.Genres ?? new List<string>(),
                    AverageRating = item.Movie.AverageRating
                }
                : null;

            return new WatchlistItemDTO
            {
                Id = item.Id,
                MovieId = item.MovieId,
                Movie = movie,
                Status = item.Status.ToString(),
                AddedAt = item.AddedAt
            };
        }
    }
}
