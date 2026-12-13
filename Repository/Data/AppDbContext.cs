using Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Repository.Data
{
    public class AppDbContext : DbContext
    {

        public DbSet<User> Users { get; set; }

        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Aydan;" +
                "Database=TourProject;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate = True;");

        }
    }
}
