using backend.DTOs.Admin.Inventory;
using backend.DTOs.Common;
using backend.Models.Inventory;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace backend.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ActiveUser", Roles = "Admin")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _inventoryService;

    public InventoryController(InventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet("{productId}")]
    public async Task<ApiResponse<Inventory>> GetByProductId(string productId)
    {
        return await _inventoryService.GetInventorybyProductIdAsync(productId);
    }

    [HttpGet("low-stock")]
    public async Task<ApiResponse<List<Inventory>>> GetLowStock()
    {
        return await _inventoryService.GetLowStockAsync();
    }

    [HttpGet("transactions/{productid}")]
    public async Task<ApiResponse<List<InventoryTransaction>>> GetTransactionHistory(
        string productId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _inventoryService.GetTransactionHistoryAsync(productId, pageNumber, pageSize);
    }

    [HttpPost("save")]
    public async Task<ApiResponse<Inventory>> InitializeInventory([FromBody] InitializeInventoryRequest request)
    {
        return await _inventoryService.InitializeInventoryAsync(request.ProductId, request.OnHandQuantity, request.ReorderLevel);

    }
    [HttpPost("receive")]
    public async Task<ApiResponse<Inventory>> ReceiveStock(
    [FromBody] ReceiveStockRequest request)
    {
        return await _inventoryService.ReceiveStockAsync(request.ProductId, request.Quantity, request.Reason);

    }
    [HttpPost("adjust")]
    public async Task<ApiResponse<Inventory>> AdjustStock(
    [FromBody] UpdateStockRequest request)
    {
        return await _inventoryService.AdjustStockAsync(request.ProductId, request.QuantityChange, request.Reason);
    }
}