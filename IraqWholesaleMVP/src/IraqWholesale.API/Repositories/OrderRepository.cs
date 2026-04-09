using IraqWholesale.Domain.Models;
using IraqWholesale.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IraqWholesale.API.Repositories;

/// <summary>
/// Concrete implementation of IOrderRepository using Entity Framework Core.
/// </summary>
public class OrderRepository : IOrderRepository
{
    private readonly WholesaleDbContext _context;

    public OrderRepository(WholesaleDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Order> CreateAsync(Order order)
    {
        // Set order date to current UTC time
        order.OrderDate = DateTime.UtcNow;
        order.Status = OrderStatus.Pending;

        // Add the order to the database
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        return order;
    }

    /// <inheritdoc />
    public async Task<Order?> GetByIdWithItemsAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    /// <inheritdoc />
    public async Task<List<Order>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<bool> UpdateStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(orderId);
        
        if (order == null)
        {
            return false;
        }

        order.Status = status;
        await _context.SaveChangesAsync();
        
        return true;
    }
}
