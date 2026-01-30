using MovieApp.Domain;
using MovieApp.Domain.DomainModels;
using MovieApp.Domain.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MovieApp.Repository;

public class ApplicationDbContext : IdentityDbContext<MovieAppApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure WatchlistItem relationships
        modelBuilder.Entity<WatchlistItem>()
            .HasOne(wi => wi.Watchlist)
            .WithMany(w => w.WatchlistItems)
            .HasForeignKey(wi => wi.WatchlistId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WatchlistItem>()
            .HasOne(wi => wi.Movie)
            .WithMany(m => m.WatchlistItems)
            .HasForeignKey(wi => wi.MovieId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Watchlist relationship with User
        modelBuilder.Entity<Watchlist>()
            .HasOne(w => w.User)
            .WithMany()
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Review relationships
        modelBuilder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Movie)
            .WithMany(m => m.Reviews)
            .HasForeignKey(r => r.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Movie Genres as JSON
        modelBuilder.Entity<Movie>()
            .Property(m => m.Genres)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => v == null ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!) ?? new List<string>());
    }
    
    // Movie Watchlist entities
    public virtual DbSet<Movie> Movies { get; set; }
    public virtual DbSet<Watchlist> Watchlists { get; set; }
    public virtual DbSet<WatchlistItem> WatchlistItems { get; set; }
    public virtual DbSet<Review> Reviews { get; set; }
    public virtual DbSet<EmailMessage> EmailMessages { get; set; }
    
}
