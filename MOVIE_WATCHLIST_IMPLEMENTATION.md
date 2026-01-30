# Movie Watchlist System Implementation

## Overview
This document describes the implementation of the Movie Watchlist system following Onion Architecture principles.

## What Was Implemented

### 1. Domain Models (EShop.Domain/DomainModels/)
- **WatchStatus.cs** - Enum for Planned/Watched status
- **Movie.cs** - Movie entity with transformed fields from TMDb API
- **Watchlist.cs** - User's watchlist collection
- **WatchlistItem.cs** - Many-to-many relationship between Watchlist and Movie
- **Review.cs** - User reviews for movies

### 2. DTOs (EShop.Domain/DTO/)
- **MovieDTO.cs** - Movie data transfer objects
- **WatchlistDTO.cs** - Watchlist and WatchlistItem DTOs
- **ReviewDTO.cs** - Review DTOs

### 3. Services (EShop.Service/)
- **ITmdbClient.cs / TmdbClient.cs** - TMDb API integration
- **IMovieService.cs / MovieService.cs** - Movie operations
- **IWatchlistService.cs / WatchlistService.cs** - Watchlist CRUD operations
- **IReviewService.cs / ReviewService.cs** - Review operations

### 4. API Controllers (EShop.Web/Controllers/API/)
- **MoviesController.cs** - Movie search, import, and library management
- **WatchlistsController.cs** - Watchlist CRUD and item management
- **ReviewsController.cs** - Review CRUD operations

### 5. Database Configuration
- Updated **ApplicationDbContext.cs** with new DbSets
- Added entity relationship configuration in OnModelCreating

## API Endpoints

### Movies
- `GET /api/movies/search?query={query}` - Search movies from TMDb API
- `POST /api/movies/import/{externalId}` - Import movie from TMDb to database
- `GET /api/movies/{id}` - Get movie by ID
- `GET /api/movies/library` - Get all imported movies
- `DELETE /api/movies/{id}` - Delete movie from library

### Watchlists
- `POST /api/watchlists` - Create watchlist
- `GET /api/watchlists` - Get user's watchlists
- `GET /api/watchlists/{id}` - Get watchlist by ID
- `PUT /api/watchlists/{id}` - Update watchlist
- `DELETE /api/watchlists/{id}` - Delete watchlist
- `POST /api/watchlists/{id}/items` - Add movie to watchlist
- `DELETE /api/watchlists/{id}/items/{movieId}` - Remove movie from watchlist
- `GET /api/watchlists/{id}/items` - Get watchlist items
- `POST /api/watchlists/{id}/items/{movieId}/mark-watched` - Mark movie as watched
- `POST /api/watchlists/{id}/items/{movieId}/rate` - Rate movie (1-10)

### Reviews
- `POST /api/reviews/movies/{movieId}` - Create review
- `GET /api/reviews/movies/{movieId}` - Get movie reviews
- `GET /api/reviews/{reviewId}` - Get review by ID
- `PUT /api/reviews/{reviewId}` - Update review
- `DELETE /api/reviews/{reviewId}` - Delete review

## Setup Instructions

### 1. Configure TMDb API Key
Add your TMDb API key to `appsettings.json`:
```json
"Tmdb": {
  "ApiKey": "your_tmdb_api_key_here"
}
```

To get a TMDb API key:
1. Go to https://www.themoviedb.org/
2. Create an account
3. Go to Settings > API
4. Request an API key

### 2. Create Database Migration
Run the following command in the project root:
```bash
dotnet ef migrations add AddMovieWatchlistEntities --project EShop.Repository --startup-project EShop.Web
```

If `dotnet ef` is not installed:
```bash
dotnet tool install --global dotnet-ef
```

### 3. Update Database
```bash
dotnet ef database update --project EShop.Repository --startup-project EShop.Web
```

## Features Implemented

✅ Search movies from TMDb API
✅ Import movies to local database with transformed fields:
   - Year extraction from release_date
   - PosterUrl transformation
   - PopularityScore calculation (vote_average * log10(vote_count + 1))
   - ShortOverview (first 160 characters)
   - MainGenres (top 2 genres)

✅ Full CRUD for Watchlists
✅ Add/Remove movies from watchlists
✅ Mark movies as watched (with WatchedAt timestamp)
✅ Rate movies (PersonalRating 1-10)
✅ Full CRUD for Reviews
✅ User authentication required for all endpoints

## Architecture

The implementation follows Onion Architecture:
- **Domain Layer**: Entities, Enums, DTOs
- **Application Layer**: Service interfaces and implementations
- **Infrastructure Layer**: Repository pattern, EF Core, TMDb client
- **Presentation Layer**: API Controllers

## Notes

- All endpoints require authentication (`[Authorize]` attribute)
- User ID is extracted from JWT claims
- Foreign key relationships are properly configured
- Cascade delete is configured for WatchlistItems when Watchlist is deleted
- Restrict delete is configured for WatchlistItems when Movie is deleted (to prevent data loss)
