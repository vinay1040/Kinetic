using backend.Controllers;
using backend.DTOs.Addresses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Security.Claims;
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ActiveUser")]

public class AddressController : ControllerBase
{
    private readonly AddressService _addressService;
    public AddressController(AddressService service)
    {
        _addressService = service;
    }
    [HttpGet("GetAddress")]
    public async Task<IActionResult> GetAddress()
    {
        var userIdClaim = User.FindFirstValue("sub") ??
        User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdClaim) ||
        !ObjectId.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }
        var addresses = await _addressService.GetAddressAsync(userId);
        if (addresses is null)
        {
            return NotFound(new
            {
                message = "User Not Found"
            });
        }
        return Ok(addresses);
    }
    [HttpPost("save")]
    public async Task<IActionResult> SaveAddress([FromBody] AddressRequest request)
    {
        var userIdClaim = User.FindFirstValue("sub") ??
        User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userIdClaim) ||
        !ObjectId.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }
        if (!string.IsNullOrWhiteSpace(request.Id) &&
            !ObjectId.TryParse(request.Id, out _))
        {
            return BadRequest("Invalid address ID.");
        }
        var address = await _addressService.SaveAddressAsync(userId, request);
        if (address is null)
        {
            return NotFound(new
            {
                message = "User or address not found."
            });
        }

        if (string.IsNullOrWhiteSpace(request.Id))
            return StatusCode(StatusCodes.Status201Created, address);

        return Ok(address);
    }
    [HttpPost("Delete")]
    public async Task<IActionResult> DeleteAddress([FromQuery] string addressId)
    {
        var userIdClaim = User.FindFirstValue("sub") ??
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!ObjectId.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        if (!ObjectId.TryParse(addressId, out var parsedAddressId))
            return BadRequest("Invalid address ID.");

        var result = await _addressService.DeleteAddressAsync(userId, parsedAddressId);

        if (!result)
            return NotFound("Address not found.");

        return Ok(new { message = "Address deleted successfully." });
    }
}