using System.Security.Claims;
using backend.DTOs.Cart;
using backend.DTOs.Common;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/cart")]
[Authorize(Policy = "ActiveUser")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;
    public CartController(CartService service)
    {
        _cartService = service;
    }
    private string GetCurrentUserId()
    {
        return User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    }

    [HttpGet("GetCart")]
    public async Task<ApiResponse<Cart>> GetCart()
    {
        return await _cartService.GetCartAsync(GetCurrentUserId());
    }

    [HttpPost("save")]
    public async Task<ApiResponse<Cart>> AddItems(
        [FromBody] CartItemRequest request)
    {
        return await _cartService.AddItemAsync(
            GetCurrentUserId(),
            request.ProductId,
            request.Quantity
        );
    }

    [HttpPost("items/update/{productId}")]
    public async Task<ApiResponse<Cart>> UpdateCart(
        string productId,
        [FromBody] UpdateCartQuantityRequest request)
    {
        return await _cartService.UpdateCartAsync(
            GetCurrentUserId(),
            productId,
            request.Quantity
        );
    }

    [HttpPost("items/remove/{productId}")]
    public async Task<ApiResponse<Cart>> DeleteCartItem(string productId)
    {
        return await _cartService.RemoveItemAsync(
            GetCurrentUserId(),
            productId
        );
    }

    [HttpPost("clear")]
    public async Task<ApiResponse<bool>> ClearCart()
    {
        return await _cartService.ClearCartAsync(GetCurrentUserId());
    }
}