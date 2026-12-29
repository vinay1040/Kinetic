using System.Security.Claims;
using backend.DTOs.Common;
using backend.DTOs.Wishlist;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/wishlist")]
[Authorize(Policy = "ActiveUser")]
public class WishlistController : ControllerBase
{
    private readonly WishlistService _wishlistService;

    public WishlistController(WishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    private string GetUserId()
    {
        return User.FindFirstValue("sub") ??
               User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    }

    [HttpGet("Get")]
    public async Task<ApiResponse<List<string>>> GetWishlist()
        => await _wishlistService.GetWishlistAsync(GetUserId());

    [HttpPost("save")]
    public async Task<ApiResponse<bool>> AddToWishlist([FromBody] WishlistRequest request)
        => await _wishlistService.AddAsync(GetUserId(), request.ProductId);

    [HttpPost("remove")]
    public async Task<ApiResponse<bool>> RemoveFromWishlist([FromBody] WishlistRequest request)
        => await _wishlistService.RemoveAsync(GetUserId(), request.ProductId);

    [HttpPost("clear")]
    public async Task<ApiResponse<bool>> ClearWishlist()
        => await _wishlistService.ClearAsync(GetUserId());
}