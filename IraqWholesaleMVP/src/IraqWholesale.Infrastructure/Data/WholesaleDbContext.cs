using IraqWholesale.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace IraqWholesale.Infrastructure.Data;

/// <summary>
/// Entity Framework Core DbContext for the Iraq Wholesale Marketplace.
/// Configures the database context with PostgreSQL provider.
/// </summary>
public class WholesaleDbContext : DbContext
{
    public WholesaleDbContext(DbContextOptions<WholesaleDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// DbSet for Products
    /// </summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>
    /// DbSet for Orders
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// DbSet for OrderItems
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>
    /// Configure model relationships and constraints
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.StockQuantity).IsRequired();
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Category).HasMaxLength(100);
            
            // Index on Category for faster filtering
            entity.HasIndex(e => e.Category);
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RetailerName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.RetailerPhone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.RetailerAddress).IsRequired().HasMaxLength(500);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.OrderDate).IsRequired();
            entity.Property(e => e.Status).IsRequired();

            // Index on OrderDate for reporting
            entity.HasIndex(e => e.OrderDate);
            
            // One-to-many relationship with OrderItems
            entity.HasMany(e => e.OrderItems)
                  .WithOne(e => e.Order)
                  .HasForeignKey(e => e.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderId).IsRequired();
            entity.Property(e => e.ProductId).IsRequired();
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();

            // One-to-many relationship with Product
            entity.HasOne(e => e.Product)
                  .WithMany()
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Restrict); // Prevent accidental product deletion
        });
    }
}
