namespace IraqWholesale.Domain.Models;

/// <summary>
/// Represents an individual item within an order.
/// </summary>
public class OrderItem
{
    public int Id { get; set; }
    
    /// <summary>
    /// Reference to the parent order
    /// </summary>
    public int OrderId { get; set; }
    
    /// <summary>
    /// Navigation property for the order
    /// </summary>
    public Order? Order { get; set; }
    
    /// <summary>
    /// Reference to the product
    /// </summary>
    public int ProductId { get; set; }
    
    /// <summary>
    /// Navigation property for the product
    /// </summary>
    public Product? Product { get; set; }
    
    /// <summary>
    /// Quantity of the product ordered
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Unit price at the time of order (in IQD)
    /// </summary>
    public decimal UnitPrice { get; set; }
}
