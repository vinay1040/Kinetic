using backend.data;
using backend.DTOs.Addresses;
using backend.Models;
using backend.Services;
using MongoDB.Bson;
using MongoDB.Driver;
using backend.Models.Addresses;
using backend.DTOs.Common;
public class AddressService
{
    private readonly MongoDbContext _context;
    public AddressService(MongoDbContext context)
    {
        _context = context;
    }
    public async Task<User?> GetUserAsync(ObjectId userId)
    {
        return await _context.Users.Find(user => user.Id == userId && user.IsActive).FirstOrDefaultAsync();
    }
    private static AddressResponse MapToResponse(Address address)
    {
        return new AddressResponse
        {
            Id = address.Id.ToString(),
            Label = address.Label,
            FullName = address.FullName,
            Phone = address.Phone,
            AddressLine1 = address.AddressLine1,
            AddressLine2 = address.AddressLine2,
            City = address.City,
            State = address.State,
            PostalCode = address.PostalCode,
            Country = address.Country,
            IsDefault = address.IsDefault
        };
    }
    private Address CreateAddress(AddressRequest request)
    {
        return new Address
        {
            Id = ObjectId.GenerateNewId(),
            Label = request.Label,
            FullName = request.FullName,
            Phone = request.Phone,
            AddressLine1 = request.AddressLine1,
            AddressLine2 = request.AddressLine2,
            City = request.City,
            State = request.State,
            PostalCode = request.PostalCode,
            Country = request.Country,
            IsDefault = false
        };
    }
    public async Task<ApiResponse<List<AddressResponse>>> GetAddressAsync(
    string userId)
    {
        var response = new ApiResponse<List<AddressResponse>>();

        try
        {
            if (!ObjectId.TryParse(userId, out var parsedUserId))
                return response.ErrorResponse("Invalid user ID");

            var user = await GetUserAsync(parsedUserId);

            if (user is null)
                return response.ErrorResponse("User not found");

            var addresses = user.Addresses.Select(MapToResponse).ToList();

            response = ApiResponse<List<AddressResponse>>.SuccessResponse(
                addresses,
                "Addresses retrieved successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve addresses");
        }
    }
    public async Task<ApiResponse<AddressResponse>> SaveAddressAsync(
    ObjectId userId, AddressRequest request)
    {
        var response = new ApiResponse<AddressResponse>();
        try
        {
            var user = await GetUserAsync(userId);
            if (user is null)
                return response.ErrorResponse("User not found");

            Address address;

            if (string.IsNullOrWhiteSpace(request.Id))
            {
                address = CreateAddress(request);
                address.IsDefault = user.Addresses.Count == 0 || request.IsDefault;

                if (address.IsDefault)
                {
                    foreach (var item in user.Addresses)
                        item.IsDefault = false;
                }

                user.Addresses.Add(address);
            }
            else
            {
                if (!ObjectId.TryParse(request.Id, out var addressId))
                    return response.ErrorResponse("Invalid address ID");

                var existingIndex = user.Addresses.FindIndex(
                    item => item.Id == addressId
                );

                if (existingIndex == -1)
                    return response.ErrorResponse("Address not found");

                address = CreateAddress(request);
                address.Id = addressId;
                address.IsDefault = request.IsDefault;

                if (address.IsDefault)
                {
                    foreach (var item in user.Addresses)
                        item.IsDefault = false;
                }

                user.Addresses[existingIndex] = address;
            }

            var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
            var update = Builders<User>.Update.Set(
                u => u.Addresses, user.Addresses
            );
            await _context.Users.UpdateOneAsync(filter, update);
            response = ApiResponse<AddressResponse>.SuccessResponse(
                MapToResponse(address),
                "Address saved successfully"
            );
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to save address");
        }
    }
    public async Task<ApiResponse<bool>> DeleteAddressAsync(string userId, string addressId)
    {
        var response = new ApiResponse<bool>();

        try
        {
            if (!ObjectId.TryParse(userId, out var parsedUserId))
                return response.ErrorResponse("Invalid user ID");

            if (!ObjectId.TryParse(addressId, out var parsedAddressId))
                return response.ErrorResponse("Invalid address ID");

            var user = await GetUserAsync(parsedUserId);

            if (user is null)
                return response.ErrorResponse("User not found");

            var address = user.Addresses.FirstOrDefault(
                item => item.Id == parsedAddressId
            );

            if (address is null)
                return response.ErrorResponse("Address not found");

            user.Addresses.Remove(address);

            if (address.IsDefault && user.Addresses.Count > 0)
                user.Addresses[0].IsDefault = true;

            var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
            var update = Builders<User>.Update.Set(
                u => u.Addresses, user.Addresses
            );

            await _context.Users.UpdateOneAsync(filter, update);

            response = ApiResponse<bool>.SuccessResponse(
                true,
                "Address deleted successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to delete address");
        }
    }
}