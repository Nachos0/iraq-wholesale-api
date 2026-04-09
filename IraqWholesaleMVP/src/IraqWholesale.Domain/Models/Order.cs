namespace IraqWholesale.Domain.Models;

/// <summary>
/// Represents an order placed by a retailer.
/// </summary>
public class Order
{
    public int Id { get; set; }
    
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
    /// Total amount in Iraqi Dinar (IQD)
    /// </summary>
    public decimal TotalAmount { get; set; }
    
    /// <summary>
    /// Date and time when the order was placed
    /// </summary>
    public DateTime OrderDate { get; set; }
    
    /// <summary>
    /// Current status of the order
    /// </summary>
    public OrderStatus Status { get; set; }
    
    /// <summary>
    /// Navigation property for order items
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
