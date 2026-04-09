using IraqWholesale.Domain.Models;

namespace IraqWholesale.Application.DTOs;

/// <summary>
/// Data Transfer Object for creating a new order.
/// Used to receive order data from the client.
/// </summary>
public class CreateOrderDto
{
    /// <summary>
    /// Name of the retailer (shop owner)
    /// </summary>
    public string RetailerName { get; set; } = string.Empty;
    
    /// <summary>
    /// Contact phone number of the retailer
    /// </summary>
    public string RetailerPhone { get; set; } = string.Empty;
    
    /// <summary>
    /// Delivery address (e.g., "Al Qurnah Markets, Shop #12")
    /// </summary>
    public string RetailerAddress { get; set; } = string.Empty;
    
    /// <summary>
    /// List of items in the order
    /// </summary>
    public List<OrderItemDto> Items { get; set; } = new();
}

/// <summary>
/// Data Transfer Object for an order item within a create order request.
/// </summary>
public class OrderItemDto
{
    /// <summary>
    /// Product ID
    /// </summary>
    public int ProductId { get; set; }
    
    /// <summary>
    /// Quantity of the product to order
    /// </summary>
    public int Quantity { get; set; }
}

/// <summary>
/// Data Transfer Object for returning product information.
/// </summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

/// <summary>
/// Data Transfer Object for returning order information.
/// </summary>
public class OrderDto
{
    public int Id { get; set; }
    public string RetailerName { get; set; } = string.Empty;
    public string RetailerPhone { get; set; } = string.Empty;
    public string RetailerAddress { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
}
