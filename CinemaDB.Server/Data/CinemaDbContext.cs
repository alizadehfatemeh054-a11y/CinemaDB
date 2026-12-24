
using Microsoft.EntityFrameworkCore;
using CinemaDB.Server.Models;

namespace CinemaDB.Server.Data
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cinema> Cinemas { get; set; }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<Hall> Halls { get; set; }

        public DbSet<Seat> Seats { get; set; }

        public DbSet<Showtime> Showtimes { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<MovieGenre> MovieGenres { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Payment> Payments { get; set; }

       
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Cinema>().ToTable("Cinema");
    modelBuilder.Entity<Movie>().ToTable("Movie");
    modelBuilder.Entity<Hall>().ToTable("Hall");
    modelBuilder.Entity<Seat>().ToTable("Seat");
    modelBuilder.Entity<Showtime>().ToTable("Showtime");
    modelBuilder.Entity<Genre>().ToTable("Genre");
    modelBuilder.Entity<MovieGenre>().ToTable("MovieGenre");
    modelBuilder.Entity<Ticket>().ToTable("Ticket");
    modelBuilder.Entity<Customer>().ToTable("Customer");
    modelBuilder.Entity<Booking>().ToTable("Booking");
    modelBuilder.Entity<Payment>().ToTable("Payment");

    modelBuilder.Entity<MovieGenre>()
        .HasKey(mg => new { mg.MovieID, mg.GenreID });
}

    }
}


