using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository.Data
{
    public class AppDbContext : DbContext
    {
        private const string ConnectionString = @"Server=localhost\SQLEXPRESS;Database=TourAndBookingDb;Trusted_Connection=True;TrustServerCertificate=True";
        private const string AzerbaijaniCollation = "Azeri_Latin_100_CI_AS";

        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tour>().Property(t => t.Name).HasMaxLength(100).UseCollation(AzerbaijaniCollation);
            modelBuilder.Entity<Tour>().Property(t => t.Destination).HasMaxLength(100).UseCollation(AzerbaijaniCollation);
            modelBuilder.Entity<Tour>().Property(t => t.Price).HasPrecision(10, 2);

            modelBuilder.Entity<Booking>().Property(b => b.CustomerName).HasMaxLength(100).UseCollation(AzerbaijaniCollation);
            modelBuilder.Entity<Booking>().Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Tour)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TourId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>().Property(u => u.FullName).HasMaxLength(100);
            modelBuilder.Entity<User>().Property(u => u.Email).HasMaxLength(150);
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        }
    }
}
