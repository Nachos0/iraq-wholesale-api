using IraqWholesale.Application.DTOs;
using IraqWholesale.Application.Repositories;
using IraqWholesale.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace IraqWholesale.API.Controllers;

/// <summary>
/// Controller for managing product catalog operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductRepository productRepository,
        ILogger<ProductsController> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all products in the catalog.
    /// This endpoint is critical for the mobile app's offline caching.
    /// </summary>
    /// <returns>List of all products</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<ProductDto>>> GetAllProducts()
    {
        try
        {
            _logger.LogInformation("Fetching all products");
            
            var products = await _productRepository.GetAllAsync();
            
            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                Category = p.Category
            }).ToList();

            _logger.LogInformation($"Returned {productDtos.Count} products");
            return Ok(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching products");
            return StatusCode(500, "An error occurred while fetching products.");
        }
    }

    /// <summary>
    /// Get products filtered by category.
    /// </summary>
    /// <param name="category">Category name to filter by</param>
    /// <returns>List of products in the specified category</returns>
    [HttpGet("category/{category}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<ProductDto>>> GetProductsByCategory(string category)
    {
        try
        {
            _logger.LogInformation($"Fetching products for category: {category}");
            
            var products = await _productRepository.GetByCategoryAsync(category);
            
            if (!products.Any())
            {
                _logger.LogWarning($"No products found for category: {category}");
                return NotFound($"No products found in category '{category}'");
            }

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                Category = p.Category
            }).ToList();

            return Ok(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error fetching products for category: {category}");
            return StatusCode(500, "An error occurred while fetching products.");
        }
    }

    /// <summary>
    /// Get a single product by ID.
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Product details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ProductDto>> GetProductById(int id)
    {
        try
        {
            _logger.LogInformation($"Fetching product with ID: {id}");
            
            var product = await _productRepository.GetByIdAsync(id);
            
            if (product == null)
            {
                _logger.LogWarning($"Product not found with ID: {id}");
                return NotFound($"Product with ID {id} not found");
            }

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                Category = product.Category
            };

            return Ok(productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error fetching product with ID: {id}");
            return StatusCode(500, "An error occurred while fetching the product.");
        }
    }
}
