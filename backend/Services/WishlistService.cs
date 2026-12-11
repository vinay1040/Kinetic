

using backend.data;
using backend.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace backend.Services;

public class WishlistService
{
    private readonly MongoDbContext _context;
    public WishlistService(MongoDbContext context)
    {
        _context = context;
    }
    public async Task<Wishlist?> GetWishlistAsync(string userId)
    {
        return await _context.Wishlist.Find(w => w.UserId == userId).FirstOrDefaultAsync();
    }
    public async Task AddAsync(string userId, string productId)
    {
        var filter = Builders<Wishlist>.Filter
            .Eq(wishlist => wishlist.UserId, userId);

        var update = Builders<Wishlist>.Update
            .AddToSet(wishlist => wishlist.ProductIds, productId)
            .Set(wishlist => wishlist.UpdatedAt, DateTime.UtcNow)
            .SetOnInsert(wishlist => wishlist.CreatedAt, DateTime.UtcNow);

        await _context.Wishlist.UpdateOneAsync(
            filter,
            update,
            new UpdateOptions { IsUpsert = true }
        );
    }
    public async Task RemoveAsync(string userId, string productId)
    {
        var filter = Builders<Wishlist>.Filter
            .Eq(wishlist => wishlist.UserId, userId);

        var update = Builders<Wishlist>.Update
            .Pull(wishlist => wishlist.ProductIds, productId)
            .Set(wishlist => wishlist.UpdatedAt, DateTime.UtcNow);

        await _context.Wishlist.UpdateOneAsync(filter, update);
    }
    public async Task ClearAsync(string userId)
    {
        var filter = Builders<Wishlist>.Filter
            .Eq(wishlist => wishlist.UserId, userId);

        var update = Builders<Wishlist>.Update
            .Set(wishlist => wishlist.ProductIds, new List<string>())
            .Set(wishlist => wishlist.UpdatedAt, DateTime.UtcNow);

        await _context.Wishlist.UpdateOneAsync(filter, update);
    }
}