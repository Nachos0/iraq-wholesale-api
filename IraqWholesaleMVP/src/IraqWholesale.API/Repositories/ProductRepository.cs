using IraqWholesale.Domain.Models;
using IraqWholesale.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IraqWholesale.API.Repositories;

/// <summary>
/// Concrete implementation of IProductRepository using Entity Framework Core.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly WholesaleDbContext _context;

    public ProductRepository(WholesaleDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .OrderBy(p => p.Category)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    /// <inheritdoc />
    public async Task<List<Product>> GetByCategoryAsync(string category)
    {
        return await _context.Products
            .Where(p => p.Category == category)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    /// <remarks>
    /// Uses optimistic concurrency by checking stock before update.
    /// This prevents stock from going below zero in concurrent scenarios.
    /// </remarks>
    public async Task<bool> DecreaseStockAsync(int productId, int quantity)
    {
        var product = await _context.Products.FindAsync(productId);
        
        if (product == null)
        {
            return false;
        }

        // Check if sufficient stock is available
        if (product.StockQuantity < quantity)
        {
            return false;
        }

        // Decrease stock
        product.StockQuantity -= quantity;
        
        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Concurrency conflict occurred - another request modified the stock
            // In production, you might want to retry or log this
            return false;
        }
    }
}
