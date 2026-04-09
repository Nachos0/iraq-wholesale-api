namespace IraqWholesale.Domain.Models;

/// <summary>
/// Represents a product in the wholesale catalog.
/// </summary>
public class Product
{
    public int Id { get; set; }
    
    /// <summary>
    /// Product name (e.g., "Basmati Rice 10kg")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Detailed description of the product
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Price in Iraqi Dinar (IQD)
    /// </summary>
    public decimal Price { get; set; }
    
    /// <summary>
    /// Available stock quantity
    /// </summary>
    public int StockQuantity { get; set; }
    
    /// <summary>
    /// URL to product image
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;
    
    /// <summary>
    /// Product category (e.g., "Food", "Beverages", "Cleaning")
    /// </summary>
    public string Category { get; set; } = string.Empty;
}
