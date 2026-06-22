using Microsoft.EntityFrameworkCore;
using ResturangAPI.Models;

namespace ResturangAPI.Data
{
    // Behåll
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options) { }

        public DbSet<Table> Tables { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!;
        public DbSet<MenuItem> MenuItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table
            modelBuilder.Entity<Table>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.HasIndex(t => t.tableNumber).IsUnique();
                eb.Property(t => t.tableNumber).IsRequired();
                eb.Property(t => t.capacity).IsRequired();
            });

            // Customer
            modelBuilder.Entity<Customer>(eb =>
            {
                eb.HasKey(c => c.Id);
                eb.Property(c => c.Name).IsRequired();
                eb.Property(c => c.PhoneNumber).IsRequired();
                eb.Property(c => c.Email).IsRequired(false);
                eb.HasMany(c => c.Bookings)
                  .WithOne(b => b.Customer)
                  .HasForeignKey(b => b.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
            });

            // Booking
            modelBuilder.Entity<Booking>(eb =>
            {
                eb.HasKey(b => b.Id);
                eb.Property(b => b.BookingTime).IsRequired();
                eb.Property(b => b.NumberOfGuests).IsRequired();
                eb.HasOne(b => b.Table)
                  .WithMany() // Lägg till List<Booking> Bookings i Table-modellen senare för tvåvägsnavigering
                  .HasForeignKey(b => b.TableId)
                  .OnDelete(DeleteBehavior.Restrict);
            });

            // Admin
            modelBuilder.Entity<Admin>(eb =>
            {
                eb.HasKey(a => a.Id);
                eb.Property(a => a.Username).IsRequired();
                eb.Property(a => a.PasswordHash).IsRequired();


            });

            // MenuItem
            modelBuilder.Entity<MenuItem>(eb =>
            {
                eb.HasKey(m => m.Id);
                eb.Property(m => m.MenuItemName).IsRequired();
                eb.Property(m => m.Price).IsRequired().HasColumnType("decimal(18,2)");
                eb.Property(m => m.Description).IsRequired(false);
                eb.Property(m => m.IsPopular).IsRequired();
            });
        }
    }
}