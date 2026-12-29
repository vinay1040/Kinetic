using backend.data;
using backend.DTOs.Common;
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
    public async Task<ApiResponse<List<string>>> GetWishlistAsync(string userId)
    {
        var response = new ApiResponse<List<string>>();
        try
        {
            if (!ObjectId.TryParse(userId, out _))
                return response.ErrorResponse("Invalid user ID");

            var wishlist = await _context.Wishlist
                .Find(w => w.UserId == userId)
                .FirstOrDefaultAsync();

            var productIds = wishlist?.ProductIds ?? new List<string>();

            response = ApiResponse<List<string>>.SuccessResponse(
                productIds,
                productIds.Count == 0
                    ? "Your wishlist is empty"
                    : "Wishlist retrieved successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve wishlist");
        }
    }
    public async Task<ApiResponse<bool>> AddAsync(string userId, string productId)
    {
        var response = new ApiResponse<bool>();
        try
        {
            if (!ObjectId.TryParse(userId, out _))
                return response.ErrorResponse("Invalid user ID");
            if (!ObjectId.TryParse(productId, out var productObjectId))
                return response.ErrorResponse("Invalid product ID");
            var productExists = await _context.Products
                .Find(product => product.Id == productObjectId && product.IsDeleted != true)
                .AnyAsync();
            if (!productExists)
                return response.ErrorResponse("Product not found");
            var filter = Builders<Wishlist>.Filter.Eq(w => w.UserId, userId);
            var update = Builders<Wishlist>.Update
                .AddToSet(w => w.ProductIds, productId)
                .Set(w => w.UpdatedAt, DateTime.UtcNow)
                .SetOnInsert(w => w.CreatedAt, DateTime.UtcNow);
            await _context.Wishlist.UpdateOneAsync(
                filter,
                update,
                new UpdateOptions { IsUpsert = true }
            );
            response = ApiResponse<bool>.SuccessResponse(true, "Product added to wishlist");
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to add product to wishlist");
        }
    }
    public async Task<ApiResponse<bool>> RemoveAsync(string userId, string productId)
    {
        var response = new ApiResponse<bool>();
        try
        {
            if (!ObjectId.TryParse(userId, out _))
                return response.ErrorResponse("Invalid user ID");
            if (!ObjectId.TryParse(productId, out _))
                return response.ErrorResponse("Invalid product ID");
            var filter = Builders<Wishlist>.Filter.And(
                Builders<Wishlist>.Filter.Eq(w => w.UserId, userId),
                Builders<Wishlist>.Filter.AnyEq(w => w.ProductIds, productId)
            );
            var update = Builders<Wishlist>.Update
                .Pull(w => w.ProductIds, productId)
                .Set(w => w.UpdatedAt, DateTime.UtcNow);
            var result = await _context.Wishlist.UpdateOneAsync(filter, update);
            if (result.MatchedCount == 0)
                return response.ErrorResponse("Product not found in wishlist");
            response = ApiResponse<bool>.SuccessResponse(true, "Product removed from wishlist");
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to remove product from wishlist");
        }
    }
    public async Task<ApiResponse<bool>> ClearAsync(string userId)
    {
        var response = new ApiResponse<bool>();
        try
        {
            if (!ObjectId.TryParse(userId, out _))
                return response.ErrorResponse("Invalid user ID");
            var filter = Builders<Wishlist>.Filter.Eq(w => w.UserId, userId);
            var update = Builders<Wishlist>.Update
                .Set(w => w.ProductIds, new List<string>())
                .Set(w => w.UpdatedAt, DateTime.UtcNow);
            var result = await _context.Wishlist.UpdateOneAsync(filter, update);
            if (result.MatchedCount == 0)
                return response.ErrorResponse("Wishlist not found");
            response = ApiResponse<bool>.SuccessResponse(true, "Wishlist cleared successfully");
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to clear wishlist");
        }
    }
}
