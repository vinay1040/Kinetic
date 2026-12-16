using backend.data;
using backend.DTOs.Addresses;
using backend.Models;
using backend.Services;
using MongoDB.Bson;
using MongoDB.Driver;
using backend.Models.Addresses;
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

    public async Task<List<AddressResponse>?> GetAddressAsync(ObjectId userId)
    {
        var user = await GetUserAsync(userId);
        if (user is null) return null;
        return user.Addresses.Select(MapToResponse).ToList();
    }

    public async Task<AddressResponse?> SaveAddressAsync(ObjectId userId, AddressRequest request)
    {
        var user = await GetUserAsync(userId);
        if (user is null) return null;
        Address address;
        if (string.IsNullOrWhiteSpace(request.Id))
        {
            address = CreateAddress(request);
            // address.Id = ObjectId.GenerateNewId();
            address.IsDefault = user.Addresses.Count == 0 || request.IsDefault;

            if (address.IsDefault)
            {
                foreach (var item in user.Addresses)
                {
                    item.IsDefault = false;
                }
            }

            user.Addresses.Add(address);
        }
        else
        {
            if (!ObjectId.TryParse(request.Id, out var addressId))
                return null;
            var existingIndex = user.Addresses.FindIndex(
                item => item.Id == addressId
            );
            if (existingIndex == -1)
                return null;
            var existingAddress = user.Addresses[existingIndex];
            address = CreateAddress(request);
            address.Id = addressId;
            address.IsDefault = request.IsDefault;
            if (address.IsDefault)
            {
                foreach (var item in user.Addresses)
                {
                    item.IsDefault = false;
                }
            }
            user.Addresses[existingIndex] = address;
        }
        var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
        var update = Builders<User>.Update.Set(u => u.Addresses, user.Addresses);
        await _context.Users.UpdateOneAsync(filter, update);
        return MapToResponse(address);
    }

    public async Task<bool> DeleteAddressAsync(ObjectId userId, ObjectId addressId)
    {
        var user = await GetUserAsync(userId);
        if (user is null) return false;
        var address = user.Addresses.FirstOrDefault(item => item.Id == addressId);
        if (address is null) return false;
        user.Addresses.Remove(address);
        if (address.IsDefault && user.Addresses.Count > 0)
        {
            user.Addresses[0].IsDefault = true;
        }
        var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
        var update = Builders<User>.Update.Set(u => u.Addresses, user.Addresses);
        await _context.Users.UpdateOneAsync(filter, update);
        return true;
    }
}