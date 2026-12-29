using Cartly.Products.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cartly.Products.Infrastructure.DbContext;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");

            entity.HasKey(p => p.ProductID);
            entity.Property(p => p.ProductID).ValueGeneratedNever();

            entity.Property(p => p.ProductName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.UnitPrice);
            entity.Property(p => p.QuantityInStock);

            entity.HasData(
                new Product { ProductID = Guid.Parse("1a2b3c4d-0001-4000-8000-000000000001"), ProductName = "Wireless Mouse",      Category = "Electronics", UnitPrice = 25.99,  QuantityInStock = 150 },
                new Product { ProductID = Guid.Parse("1a2b3c4d-0002-4000-8000-000000000002"), ProductName = "Mechanical Keyboard", Category = "Electronics", UnitPrice = 89.50,  QuantityInStock = 75 },
                new Product { ProductID = Guid.Parse("1a2b3c4d-0003-4000-8000-000000000003"), ProductName = "Office Chair",        Category = "Furniture",   UnitPrice = 199.00, QuantityInStock = 20 },
                new Product { ProductID = Guid.Parse("1a2b3c4d-0004-4000-8000-000000000004"), ProductName = "Coffee Mug",          Category = "Kitchen",     UnitPrice = 9.99,   QuantityInStock = 300 },
                new Product { ProductID = Guid.Parse("1a2b3c4d-0005-4000-8000-000000000005"), ProductName = "Running Shoes",       Category = "Sports",      UnitPrice = 120.00, QuantityInStock = 40 });
        });
    }
}
