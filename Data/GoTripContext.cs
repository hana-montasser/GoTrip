using GoTrip.Models;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Data
{
    // Database tables used by GoTrip.
    public class GoTripContext : DbContext
    {
        public GoTripContext(DbContextOptions<GoTripContext> options) : base(options)
        {
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<TravelActivity> Activities { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<TripActivity> TripActivities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.DestinationId })
                .IsUnique();
        }
    }
}
