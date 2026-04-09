using IraqWholesale.Domain.Models;

namespace IraqWholesale.Application.Repositories;

/// <summary>
/// Repository interface for Product operations.
/// Defines the contract for product data access.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Retrieves all products from the database.
    /// </summary>
    /// <returns>List of all products</returns>
    Task<List<Product>> GetAllAsync();
    
    /// <summary>
    /// Retrieves a product by its ID.
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Product if found, null otherwise</returns>
    Task<Product?> GetByIdAsync(int id);
    
    /// <summary>
    /// Retrieves products by category.
    /// </summary>
    /// <param name="category">Category name</param>
    /// <returns>List of products in the specified category</returns>
    Task<List<Product>> GetByCategoryAsync(string category);
    
    /// <summary>
    /// Decreases stock quantity for a product.
    /// Used when an order is placed.
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="quantity">Quantity to decrease</param>
    /// <returns>True if successful, false if insufficient stock</returns>
    Task<bool> DecreaseStockAsync(int productId, int quantity);
}

/// <summary>
/// Repository interface for Order operations.
/// Defines the contract for order data access.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Creates a new order with its items.
    /// </summary>
    /// <param name="order">Order entity with items</param>
    /// <returns>The created order with generated ID</returns>
    Task<Order> CreateAsync(Order order);
    
    /// <summary>
    /// Retrieves an order by its ID including order items.
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Order with items if found, null otherwise</returns>
    Task<Order?> GetByIdWithItemsAsync(int id);
    
    /// <summary>
    /// Retrieves all orders sorted by date descending.
    /// </summary>
    /// <returns>List of all orders</returns>
    Task<List<Order>> GetAllAsync();
    
    /// <summary>
    /// Updates the status of an order.
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <param name="status">New status</param>
    /// <returns>True if successful</returns>
    Task<bool> UpdateStatusAsync(int orderId, OrderStatus status);
}
