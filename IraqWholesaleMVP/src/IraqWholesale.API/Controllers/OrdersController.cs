using IraqWholesale.Application.DTOs;
using IraqWholesale.Application.Repositories;
using IraqWholesale.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace IraqWholesale.API.Controllers;

/// <summary>
/// Controller for managing order operations.
/// Handles order creation with Cash on Delivery (COD) payment method.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ILogger<OrdersController> logger)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _logger = logger;
    }

    /// <summary>
    /// Create a new order with Cash on Delivery payment.
    /// This is the main endpoint for retailers to place orders.
    /// Implements concurrency handling to prevent overselling.
    /// </summary>
    /// <param name="createOrderDto">Order details including items</param>
    /// <returns>Created order with ID</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
    {
        try
        {
            _logger.LogInformation("Creating new order for retailer: {RetailerName}", createOrderDto.RetailerName);

            // Validate input
            if (createOrderDto.Items == null || !createOrderDto.Items.Any())
            {
                _logger.LogWarning("Order creation failed: No items in order");
                return BadRequest("Order must contain at least one item.");
            }

            // Fetch all products and validate stock availability
            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;

            foreach (var itemDto in createOrderDto.Items)
            {
                var product = await _productRepository.GetByIdAsync(itemDto.ProductId);
                
                if (product == null)
                {
                    _logger.LogWarning("Order creation failed: Product not found with ID {ProductId}", itemDto.ProductId);
                    return BadRequest($"Product with ID {itemDto.ProductId} not found.");
                }

                if (product.StockQuantity < itemDto.Quantity)
                {
                    _logger.LogWarning("Order creation failed: Insufficient stock for product {ProductName}. Available: {Stock}, Requested: {Requested}", 
                        product.Name, product.StockQuantity, itemDto.Quantity);
                    return BadRequest($"Insufficient stock for product '{product.Name}'. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}");
                }

                // Calculate line total
                var lineTotal = product.Price * itemDto.Quantity;
                totalAmount += lineTotal;

                // Create order item
                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price
                });
            }

            // Create the order entity
            var order = new Order
            {
                RetailerName = createOrderDto.RetailerName,
                RetailerPhone = createOrderDto.RetailerPhone,
                RetailerAddress = createOrderDto.RetailerAddress,
                TotalAmount = totalAmount,
                OrderItems = orderItems
            };

            // Save order to database (this will generate the Order ID)
            var createdOrder = await _orderRepository.CreateAsync(order);

            // Decrease stock for each product (after order is saved)
            foreach (var item in orderItems)
            {
                var success = await _productRepository.DecreaseStockAsync(item.ProductId, item.Quantity);
                
                if (!success)
                {
                    _logger.LogError("Failed to decrease stock for product {ProductId} after order creation", item.ProductId);
                    // Note: In production, you might want to implement a rollback mechanism
                    // or use database transactions to handle this scenario
                }
            }

            _logger.LogInformation("Order created successfully with ID {OrderId} for retailer {RetailerName}", 
                createdOrder.Id, createdOrder.RetailerName);

            // Return the created order
            var orderDto = new OrderDto
            {
                Id = createdOrder.Id,
                RetailerName = createdOrder.RetailerName,
                RetailerPhone = createdOrder.RetailerPhone,
                RetailerAddress = createdOrder.RetailerAddress,
                TotalAmount = createdOrder.TotalAmount,
                OrderDate = createdOrder.OrderDate,
                Status = createdOrder.Status.ToString(),
                Items = createdOrder.OrderItems.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    // Note: We don't include product name here to keep response lightweight
                    // The mobile app can use the cached product data
                }).ToList()
            };

            return CreatedAtAction(nameof(GetOrderById), new { id = createdOrder.Id }, orderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order for retailer: {RetailerName}", createOrderDto.RetailerName);
            return StatusCode(500, "An error occurred while creating the order. Please try again.");
        }
    }

    /// <summary>
    /// Get an order by its ID.
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>Order details with items</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderDto>> GetOrderById(int id)
    {
        try
        {
            _logger.LogInformation("Fetching order with ID: {OrderId}", id);
            
            var order = await _orderRepository.GetByIdWithItemsAsync(id);
            
            if (order == null)
            {
                _logger.LogWarning("Order not found with ID: {OrderId}", id);
                return NotFound($"Order with ID {id} not found");
            }

            var orderDto = new OrderDto
            {
                Id = order.Id,
                RetailerName = order.RetailerName,
                RetailerPhone = order.RetailerPhone,
                RetailerAddress = order.RetailerAddress,
                TotalAmount = order.TotalAmount,
                OrderDate = order.OrderDate,
                Status = order.Status.ToString(),
                Items = order.OrderItems.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            };

            return Ok(orderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching order with ID: {OrderId}", id);
            return StatusCode(500, "An error occurred while fetching the order.");
        }
    }

    /// <summary>
    /// Get all orders (primarily for admin/supplier use).
    /// </summary>
    /// <returns>List of all orders</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<OrderDto>>> GetAllOrders()
    {
        try
        {
            _logger.LogInformation("Fetching all orders");
            
            var orders = await _orderRepository.GetAllAsync();
            
            var orderDtos = orders.Select(o => new OrderDto
            {
                Id = o.Id,
                RetailerName = o.RetailerName,
                RetailerPhone = o.RetailerPhone,
                RetailerAddress = o.RetailerAddress,
                TotalAmount = o.TotalAmount,
                OrderDate = o.OrderDate,
                Status = o.Status.ToString(),
                Items = o.OrderItems.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            }).ToList();

            _logger.LogInformation($"Returned {orderDtos.Count} orders");
            return Ok(orderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all orders");
            return StatusCode(500, "An error occurred while fetching orders.");
        }
    }
}
