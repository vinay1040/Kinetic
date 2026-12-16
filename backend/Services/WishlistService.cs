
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
        return await _context.Wishlist
            .Find(w => w.UserId == userId)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> AddAsync(string userId, string productId)
    {
        if (!ObjectId.TryParse(productId, out var productObjectId))
            return false;

        var productExists = await _context.Products
            .Find(product => product.Id == productObjectId && product.IsDeleted != true)
            .AnyAsync();

        if (!productExists)
            return false;

        var filter = Builders<Wishlist>.Filter
            .Eq(w => w.UserId, userId);

        var update = Builders<Wishlist>.Update
            .AddToSet(w => w.ProductIds, productId)
            .Set(w => w.UpdatedAt, DateTime.UtcNow)
            .SetOnInsert(w => w.CreatedAt, DateTime.UtcNow);

        await _context.Wishlist.UpdateOneAsync(
            filter,
            update,
            new UpdateOptions { IsUpsert = true }
        );

        return true;
    }

    public async Task<bool> RemoveAsync(string userId, string productId)
    {
        var filter = Builders<Wishlist>.Filter.And(
            Builders<Wishlist>.Filter.Eq(w => w.UserId, userId),
            Builders<Wishlist>.Filter.AnyEq(w => w.ProductIds, productId)
        );

        var update = Builders<Wishlist>.Update
            .Pull(w => w.ProductIds, productId)
            .Set(w => w.UpdatedAt, DateTime.UtcNow);

        var result = await _context.Wishlist.UpdateOneAsync(filter, update);

        return result.MatchedCount > 0;
    }

    public async Task<bool> ClearAsync(string userId)
    {
        var filter = Builders<Wishlist>.Filter
            .Eq(w => w.UserId, userId);

        var update = Builders<Wishlist>.Update
            .Set(w => w.ProductIds, new List<string>())
            .Set(w => w.UpdatedAt, DateTime.UtcNow);

        var result = await _context.Wishlist.UpdateOneAsync(filter, update);

        return result.MatchedCount > 0;
    }
}
