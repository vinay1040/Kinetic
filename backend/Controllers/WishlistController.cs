using System.Security.Claims;
using backend.DTOs.Wishlist;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
namespace backend.Controllers;
[ApiController]
[Route("api/wishlist")]
[Authorize(Policy = "ActiveUser")]
public class WishlistController : ControllerBase
{
    private readonly WishlistService _service;

    public WishlistController(WishlistService service)
    {
        _service = service;
    }

    private string? GetUserId()
    {
        return User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    [HttpGet("Get")]
    public async Task<IActionResult> GetWishlist()
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });

        var wishlist = await _service.GetWishlistAsync(userId);

        return Ok(new
        {
            productIds = wishlist?.ProductIds ?? new List<string>(),
            message = wishlist is null
                ? "Your wishlist is empty."
                : "Wishlist retrieved successfully."
        });
    }

    [HttpPost("save")]
    public async Task<IActionResult> AddWishlist(
        [FromBody] WishlistRequest request)
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });

        if (!ObjectId.TryParse(request.ProductId, out _))
            return BadRequest(new { message = "Invalid product ID." });

        var added = await _service.AddAsync(userId, request.ProductId);

        if (!added)
            return NotFound(new { message = "Product not found." });

        return Ok(new { message = "Product added to wishlist." });
    }

    [HttpPost("remove")]
    public async Task<IActionResult> Remove(
        [FromBody] WishlistRequest request)
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });

        if (!ObjectId.TryParse(request.ProductId, out _))
            return BadRequest(new { message = "Invalid product ID." });

        var removed = await _service.RemoveAsync(userId, request.ProductId);

        if (!removed)
            return NotFound(new { message = "Product not found in wishlist." });

        return Ok(new { message = "Product removed from wishlist." });
    }

    [HttpPost("clear")]
    public async Task<IActionResult> ClearWishlist()
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(userId) || !ObjectId.TryParse(userId, out _))
            return Unauthorized(new { message = "Invalid user." });
        var cleared = await _service.ClearAsync(userId);
        if (!cleared)
            return NotFound(new { message = "Wishlist not found."});

        return Ok(new { message = "Wishlist cleared successfully."});
    }
}