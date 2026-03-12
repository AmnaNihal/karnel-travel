using KarnelTravel.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravel.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TouristSpot> TouristSpots { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Resort> Resorts { get; set; }
        public DbSet<TravelInfo> TravelInfos { get; set; }
        public DbSet<TravelPackage> TravelPackages { get; set; }

        public DbSet<Feedback> Feedbacks { get; set; }
        
    }
}
