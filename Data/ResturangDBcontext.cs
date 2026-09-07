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

           
            modelBuilder.Entity<Table>(eb =>
            {
                eb.HasKey(t => t.Id);
                eb.HasIndex(t => t.tableNumber).IsUnique();
                eb.Property(t => t.tableNumber).IsRequired();
                eb.Property(t => t.capacity).IsRequired();
            });

           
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

           
            modelBuilder.Entity<Booking>(eb =>
            {
                eb.HasKey(b => b.Id);
                eb.Property(b => b.BookingTime).IsRequired();
                eb.Property(b => b.NumberOfGuests).IsRequired();
                eb.HasOne(b => b.Table)
                  .WithMany() 
                  .HasForeignKey(b => b.TableId)
                  .OnDelete(DeleteBehavior.Restrict);
            });

            
            modelBuilder.Entity<Admin>(eb =>
            {
                eb.HasKey(a => a.Id);
                eb.Property(a => a.Username).IsRequired();
                eb.Property(a => a.PasswordHash).IsRequired();

            
                eb.HasData(new Admin
                {
                    Id = 999,  
                    Username = "Admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin")
                });
            });

          
            modelBuilder.Entity<MenuItem>(eb =>
            {
                eb.HasKey(m => m.Id);
                eb.Property(m => m.Name).IsRequired();
                eb.Property(m => m.Price).IsRequired().HasColumnType("decimal(18,2)");
                eb.Property(m => m.Description).IsRequired(false);
                eb.Property(m => m.IsPopular).IsRequired();
            });
        }
    }
}