using Microsoft.EntityFrameworkCore;
using ProjectASP.Models;

namespace ProjectASP.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ProductCategory> Categories
    {
        get
        {
            return Set<ProductCategory>();
        }
    }
    public DbSet<Product> Products
    {
        get
        {
            return Set<Product>();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory {Id = 1, Name = "Настольные игры", Description = "Игры для компании" },
            new ProductCategory {Id = 2, Name = "Головоломки", Description = "Игры для одного" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product {Id = 1, Name = "Каркассон",Description = "Стратегия про строительство замков",Price = 2500,CategoryId = 1 },
            new Product {Id = 2, Name = "Кубик Рубика", Description = "Классическая головоломка", Price = 800, CategoryId = 2 }
        );
    }
}