using backend.DTOs.Addresses;
using backend.DTOs.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    private string GetUserId()
    {
        return User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    }
    [HttpGet("GetAddress")]
    public async Task<ApiResponse<List<AddressResponse>>> GetAddress()
    {
        return await _addressService.GetAddressAsync(GetUserId());
    }
    [HttpPost("save")]
    public async Task<ApiResponse<AddressResponse>> SaveAddress(
        [FromBody] AddressRequest request)
    {
        return await _addressService.SaveAddressAsync(
            MongoDB.Bson.ObjectId.Parse(GetUserId()), request);
    }

    [HttpPost("Delete")]
    public async Task<ApiResponse<bool>> DeleteAddress(
        [FromQuery] string addressId)
    {
        return await _addressService.DeleteAddressAsync(
            GetUserId(), addressId);
    }
}