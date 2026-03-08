using Microsoft.EntityFrameworkCore;
using LifeSaver.Models;

namespace LifeSaver.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<DonationRequest> Requests { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Story> Stories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DonationRequest>().ToTable("requests");
            modelBuilder.Entity<DonationRequest>().Property(r => r.RequestId).HasColumnName("request_id");
            modelBuilder.Entity<DonationRequest>().HasKey(r => r.RequestId);

            // Seed admin user
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Name = "Admin",
                Email = "admin@lifesaver.com",
                Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                BloodGroup = "O+",
                City = "Admin City",
                Phone = "0000000000",
                Role = "admin",
                Status = "Available"
            });

            // Seed inventory
            var inventoryItems = new[]
            {
                new Inventory { Id = 1, BloodGroup = "O+", UnitsAvailable = 11 },
                new Inventory { Id = 2, BloodGroup = "A-", UnitsAvailable = 5 },
                new Inventory { Id = 3, BloodGroup = "B+", UnitsAvailable = 24 },
                new Inventory { Id = 4, BloodGroup = "Kidney", UnitsAvailable = 5 },
                new Inventory { Id = 5, BloodGroup = "A+", UnitsAvailable = 4 },
                new Inventory { Id = 6, BloodGroup = "Eyes", UnitsAvailable = 1 },
                new Inventory { Id = 7, BloodGroup = "AB-", UnitsAvailable = 1 },
            };
            modelBuilder.Entity<Inventory>().HasData(inventoryItems);
        }
    }
}
