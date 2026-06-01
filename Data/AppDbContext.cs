using Microsoft.EntityFrameworkCore;
using CarSalesApi.Models;

namespace CarSalesApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Buyer> Buyers => Set<Buyer>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Один ко многим: Brand → Cars
        modelBuilder.Entity<Car>()
            .HasOne(c => c.Brand)
            .WithMany(b => b.Cars)
            .HasForeignKey(c => c.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        // Многие ко многим: Cars ↔ Buyers через Sale
        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Car)
            .WithMany(c => c.Sales)
            .HasForeignKey(s => s.CarId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Buyer)
            .WithMany(b => b.Sales)
            .HasForeignKey(s => s.BuyerId);

        // Seed данные
        modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Toyota", Country = "Japan" },
            new Brand { Id = 2, Name = "BMW", Country = "Germany" }
        );

        modelBuilder.Entity<Car>().HasData(
            new Car { Id = 1, Model = "Camry", Year = 2023, Price = 25000, Color = "White", BrandId = 1 },
            new Car { Id = 2, Model = "X5", Year = 2022, Price = 60000, Color = "Black", BrandId = 2 }
        );
    }
}
