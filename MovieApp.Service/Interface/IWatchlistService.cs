using MovieApp.Domain.DTO;

namespace MovieApp.Service.Interface
{
    public interface IWatchlistService
    {
        WatchlistDTO CreateWatchlist(string userId, CreateWatchlistRequestDTO request);
        List<WatchlistDTO> GetUserWatchlists(string userId);
        WatchlistDTO? GetWatchlistById(Guid id, string userId);
        WatchlistDTO? UpdateWatchlist(Guid id, string userId, UpdateWatchlistRequestDTO request);
        bool DeleteWatchlist(Guid id, string userId);
        WatchlistItemDTO? AddMovieToWatchlist(Guid watchlistId, Guid movieId, string userId);
        bool RemoveMovieFromWatchlist(Guid watchlistId, Guid movieId, string userId);
        List<WatchlistItemDTO> GetWatchlistItems(Guid watchlistId, string userId);
        WatchlistItemDTO? GetWatchlistItemById(Guid watchlistId, Guid itemId, string userId);
        WatchlistItemDTO? UpdateWatchlistItem(Guid watchlistId, Guid itemId, string userId, UpdateWatchlistItemRequestDTO request);
        bool MarkMovieAsWatched(Guid watchlistId, Guid movieId, string userId);
    }
}
