using System.Security.Claims;
using backend.Controllers;
using backend.DTOs.Orders;
using backend.Models.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;
    public OrderController(OrderService service)
    {
        _orderService = service;
    }

    [HttpPost("save")]
    public async Task<IActionResult> CreateOrder([FromBody] OrderRequest request)
    {
        var userId = User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        var order = await _orderService.CreateOrderAsync(userId, request);
        if (order is null)
        {
            return BadRequest(new
            {
                message = "Unable to create order. Check your address, cart, and product stock."
            });
        }
        return StatusCode(201, new
        {
            message = "Order Created Successfully",
            order
        });
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetOrder()
    {
        var userId = User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        var order = await _orderService.GetOrdersAsync(userId);
        return Ok(order);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetOrderById(string id)
    {
        var userId = User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        var order = await _orderService.GetOrderByIdAsync(userId, id);
        if (order is null)
        {
            return NotFound(new
            {
                message = "Invalid User Id"
            });
        }
        return Ok(order);
    }
    [HttpPost("status/{id}")]
    [Authorize(Policy = "ActiveUser")]
    public async Task<IActionResult> UpdateOrderStatus(string id, [FromBody] OrderStatusRequest request)
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        if (request.Status is null)
            return BadRequest(new
            {
                message = "Order status is required."
            });

        var order = await _orderService.UpdateOrderStatusAsync(
            id,
            request.Status.Value,
            userId,
            User.IsInRole("Admin"));

        if (order is null)
            return BadRequest(new
            {
                message = "Unable to update order status."
            });

        return Ok(new
        {
            message = "Order status updated successfully.",
            order
        });
    }
    [HttpGet("admin")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrderAsync();
        return Ok(orders);
    }

    [HttpGet("admin/revenue/monthly")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<IActionResult> GetMonthlyRevenue()
    {
        var revenue = await _orderService.GetMonthlyRevenueResponsesAsync();
        return Ok(revenue);
    }

    [HttpGet("admin/dashboard")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<IActionResult> GetAdminDashboard()
    {
        var result = await _orderService.GetAdminDashboardAsync();
        return Ok(result);
    }

    [HttpGet("admin/revenue/categories")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<IActionResult> GetCategoriesRevenue()
    {
        var result = await _orderService.GetCategoryRevenueResponsesAsync();
        return Ok(result);
    }

    [HttpGet("admin/{id}")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<IActionResult> GetAdminOrderDetail(string id)
    {
        var result = await _orderService.GetAdminOrderByIdAsync(id);
        if (result is null) return NotFound(new { message = "Order not found" });
        return Ok(result);
    }
}