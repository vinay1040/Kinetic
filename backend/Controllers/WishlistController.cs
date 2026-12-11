
using System.Security.Claims;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace backend.Controllers;

[ApiController]
[Route("api/Wishlist")]
public class WishlistController : ControllerBase
{
    private readonly WishlistService _service;
    public WishlistController(WishlistService service)
    {
        _service = service;
    }
    public string? GetUserId()
    {
        return User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
    [HttpGet("Get")]
    public async Task<IActionResult> GetWishlist()
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });

        var wishlist = await _service.GetWishlistAsync(userId);

        if (wishlist == null)
        {
            return Ok(new
            {
                productIds = new List<string>(),
                message = "Your wishlist is empty."
            });
        }

        return Ok(wishlist);
    }

    [HttpPost("save")]
    public async Task<IActionResult> AddWishlist([FromBody] string productId)
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });
        await _service.AddAsync(userId, productId);
        return Ok(new { message = "Product added to wishlist." });
    }
    [HttpPost("remove")]
    public async Task<IActionResult> Remove([FromBody] string productId)
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });

        await _service.RemoveAsync(userId, productId);
        return Ok(new { message = "Product removed" });
    }
    [HttpPost("clear")]
    public async Task<IActionResult> ClearWishlist()
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });

        await _service.ClearAsync(userId);

        return Ok(new { message = "Wishlist cleared successfully." });
    }
}