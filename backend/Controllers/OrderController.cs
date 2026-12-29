using System.Security.Claims;
using backend.DTOs.Admin;
using backend.DTOs.Common;
using backend.DTOs.Orders;
using backend.Models.Orders;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/Order")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrderController(OrderService service)
    {
        _orderService = service;
    }

    [HttpGet("GetAll")]
    public Task<ApiResponse<List<OrderResponse>>> GetOrder()
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Task.FromResult(
                ApiResponse<List<OrderResponse>>.FailureResponse(
                    "User ID not found."));
        }

        return _orderService.GetOrdersAsync(userId);
    }

    [HttpGet("GetById/{id}")]
    public Task<ApiResponse<OrderResponse>> GetOrderById(string id)
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Task.FromResult(
                ApiResponse<OrderResponse>.FailureResponse(
                    "User ID not found."));
        }

        return _orderService.GetOrderByIdAsync(userId, id);
    }

    [HttpPost("save")]
    public async Task<ApiResponse<OrderResponse>> CreateOrder(
        [FromBody] OrderRequest request)
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            return ApiResponse<OrderResponse>.FailureResponse(
                "User ID not found.");
        }

        var order = await _orderService.CreateOrderAsync(userId, request);

        return order is null
            ? ApiResponse<OrderResponse>.FailureResponse("Order creation failed.")
            : ApiResponse<OrderResponse>.SuccessResponse(order);
    }

    [HttpPost("status/{id}")]
    [Authorize(Policy = "ActiveUser")]
    public Task<ApiResponse<OrderResponse>> UpdateOrderStatus(
        string id,
        [FromBody] OrderStatusRequest request)
    {
        var userId = User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Task.FromResult(
                ApiResponse<OrderResponse>.FailureResponse(
                    "User ID not found."));
        }

        if (request.Status is null)
        {
            return Task.FromResult(
                ApiResponse<OrderResponse>.FailureResponse(
                    "Order status is required."));
        }

        return _orderService.UpdateOrderStatusAsync(
            id,
            request.Status.Value,
            userId,
            User.IsInRole("Admin"));
    }

    [HttpGet("admin")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public Task<ApiResponse<List<OrderResponse>>> GetAllOrders()
    {
        return _orderService.GetAllOrderAsync();
    }

    [HttpGet("admin/revenue/monthly")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public Task<ApiResponse<List<MonthlyRevenueResponse>>> GetMonthlyRevenue()
    {
        return _orderService.GetMonthlyRevenueResponsesAsync();
    }

    [HttpGet("admin/dashboard")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public Task<ApiResponse<AdminDashboardResponse>> GetAdminDashboard()
    {
        return _orderService.GetAdminDashboardAsync();
    }

    [HttpGet("admin/revenue/categories")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public Task<ApiResponse<List<CategoryRevenueResponse>>> GetCategoriesRevenue()
    {
        return _orderService.GetCategoryRevenueResponsesAsync();
    }

    [HttpGet("admin/{id}")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public Task<ApiResponse<OrderDetailResponse>> GetAdminOrderDetail(string id)
    {
        return _orderService.GetAdminOrderByIdAsync(id);
    }
}