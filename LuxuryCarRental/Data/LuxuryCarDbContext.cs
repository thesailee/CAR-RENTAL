using LuxuryCarRental.Models;
using Microsoft.EntityFrameworkCore;

namespace LuxuryCarRental.Data
{
    public class LuxuryCarDbContext : DbContext
    {
        public LuxuryCarDbContext(DbContextOptions<LuxuryCarDbContext> options) : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<MaintenanceLog> MaintenanceLogs => Set<MaintenanceLog>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<PromoCode> PromoCodes => Set<PromoCode>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
        public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
        public DbSet<DriverApplication> DriverApplications => Set<DriverApplication>();
        public DbSet<Testimonial> Testimonials => Set<Testimonial>();
        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Vehicle -> MaintenanceLog (1-n)
            modelBuilder.Entity<MaintenanceLog>()
                .HasOne(m => m.Vehicle)
                .WithMany(v => v.MaintenanceLogs)
                .HasForeignKey(m => m.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Vehicle -> Booking (1-n)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Vehicle)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            // UserAccount -> Booking (1-n), nullable to allow guest bookings
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.UserAccount)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            // PromoCode -> Booking (1-n), nullable
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.PromoCode)
                .WithMany(p => p.Bookings)
                .HasForeignKey(b => b.PromoCodeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Vehicle -> Review (1-n)
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.Reviews)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.UserAccount)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            // Wishlist: many-to-many join table between UserAccount and Vehicle
            modelBuilder.Entity<WishlistItem>()
                .HasKey(w => new { w.UserAccountId, w.VehicleId });

            modelBuilder.Entity<WishlistItem>()
                .HasOne(w => w.UserAccount)
                .WithMany(u => u.Wishlist)
                .HasForeignKey(w => w.UserAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WishlistItem>()
                .HasOne(w => w.Vehicle)
                .WithMany(v => v.WishlistedBy)
                .HasForeignKey(w => w.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserAccount>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<PromoCode>()
                .HasIndex(p => p.Code)
                .IsUnique();
        }
    }
}
