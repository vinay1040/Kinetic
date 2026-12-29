using backend.data;
using backend.DTOs.Common;
using backend.Models;
using backend.Services;
using MongoDB.Bson;
using MongoDB.Driver;

public class CartService
{
    private readonly MongoDbContext _context;
    private readonly InventoryService _inventoryService;

    public CartService(MongoDbContext context, InventoryService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }
    public async Task<ApiResponse<Cart>> GetCartAsync(string userId)
    {
        var response = new ApiResponse<Cart>();
        try
        {
            if (!ObjectId.TryParse(userId, out _))
                return response.ErrorResponse("Invalid user ID");

            var cart = await _context.Cart
                .Find(c => c.UserId == userId)
                .FirstOrDefaultAsync();
            if (cart is null)
            {
                response = ApiResponse<Cart>.SuccessResponse(
                    new Cart { UserId = userId, Items = new List<CartItem>() },
                    "Your cart is empty"
                );
                return response;
            }
            response = ApiResponse<Cart>.SuccessResponse(
                cart,
                "Cart retrieved successfully"
            );
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve cart");
        }
    }
    public async Task<ApiResponse<Cart>> AddItemAsync(
    string userId, string productId, int quantity)
    {
        var response = new ApiResponse<Cart>();

        try
        {
            if (!ObjectId.TryParse(userId, out var userObjectId))
                return response.ErrorResponse("Invalid user ID");

            if (!ObjectId.TryParse(productId, out var productObjectId))
                return response.ErrorResponse("Invalid product ID");

            if (quantity <= 0)
                return response.ErrorResponse("Quantity must be greater than zero");

            var user = await _context.Users
                .Find(u => u.Id == userObjectId && u.IsActive)
                .FirstOrDefaultAsync();

            if (user is null)
                return response.ErrorResponse("User not found");

            var product = await _context.Products
                .Find(p => p.Id == productObjectId && p.IsDeleted != true)
                .FirstOrDefaultAsync();

            if (product is null)
                return response.ErrorResponse("Product not found");

            var inventoryResponse = await _inventoryService
                .GetInventorybyProductIdAsync(productId);

            if (!inventoryResponse.Success || inventoryResponse.Data is null)
            {
                return response.ErrorResponse("Insufficient product stock");
            }

            var inventory = inventoryResponse.Data;

            if (inventory.AvailableQuantity <= 0 ||
                quantity > inventory.AvailableQuantity)
            {
                return response.ErrorResponse("Insufficient product stock");
            }

            var cart = await _context.Cart
                .Find(c => c.UserId == userId)
                .FirstOrDefaultAsync();

            if (cart is null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    Items = new List<CartItem>
                {
                    new()
                    {
                        ProductId = productId,
                        Quantity = quantity
                    }
                }
                };
                await _context.Cart.InsertOneAsync(cart);
            }
            else
            {
                var existingItem = cart.Items
                    .FirstOrDefault(item => item.ProductId == productId);

                if (existingItem is not null)
                {
                    if (existingItem.Quantity + quantity > inventory.AvailableQuantity)
                        return response.ErrorResponse("Insufficient product stock");

                    var update = Builders<Cart>.Update
                        .Inc("Items.$.Quantity", quantity)
                        .Set(c => c.UpdatedAt, DateTime.UtcNow);

                    await _context.Cart.UpdateOneAsync(
                        c => c.Id == cart.Id &&
                             c.Items.Any(item => item.ProductId == productId),
                        update);
                }
                else
                {
                    var update = Builders<Cart>.Update
                        .Push(c => c.Items, new CartItem
                        {
                            ProductId = productId,
                            Quantity = quantity
                        })
                        .Set(c => c.UpdatedAt, DateTime.UtcNow);

                    await _context.Cart.UpdateOneAsync(
                        c => c.Id == cart.Id,
                        update);
                }
            }
            var updatedCart = await _context.Cart
                .Find(c => c.UserId == userId)
                .FirstOrDefaultAsync();

            response = ApiResponse<Cart>.SuccessResponse(
                updatedCart,
                "Product added to cart successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to add product to cart");
        }
    }
    public async Task<ApiResponse<Cart>> UpdateCartAsync(
        string userId, string productId, int quantity)
    {
        var response = new ApiResponse<Cart>();
        try
        {
            if (!ObjectId.TryParse(userId, out var userObjectId))
                return response.ErrorResponse("Invalid user ID");
            if (!ObjectId.TryParse(productId, out var productObjectId))
                return response.ErrorResponse("Invalid product ID");
            if (quantity < 1 || quantity > 100)
                return response.ErrorResponse("Quantity must be between 1 and 100");
            var user = await _context.Users
                .Find(u => u.Id == userObjectId && u.IsActive)
                .FirstOrDefaultAsync();
            if (user is null)
                return response.ErrorResponse("User not found");
            var product = await _context.Products
                .Find(p => p.Id == productObjectId && p.IsDeleted != true)
                .FirstOrDefaultAsync();
            if (product is null)
                return response.ErrorResponse("Product not found");
            var inventoryResponse = await _inventoryService
                .GetInventorybyProductIdAsync(productId);
            if (!inventoryResponse.Success || inventoryResponse.Data is null)
                return response.ErrorResponse("Insufficient product stock");

            var inventory = inventoryResponse.Data;
            if (inventory.AvailableQuantity < quantity)
                return response.ErrorResponse("Insufficient product stock");
            var update = Builders<Cart>.Update
                .Set("Items.$.Quantity", quantity)
                .Set(c => c.UpdatedAt, DateTime.UtcNow);
            var result = await _context.Cart.UpdateOneAsync(
                c => c.UserId == userId &&
                     c.Items.Any(item => item.ProductId == productId),
                update);
            if (result.MatchedCount == 0)
                return response.ErrorResponse("Cart item not found");
            var updatedCart = await _context.Cart
                .Find(c => c.UserId == userId)
                .FirstOrDefaultAsync();
            response = ApiResponse<Cart>.SuccessResponse(
                updatedCart,
                "Cart updated successfully"
            );
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to update cart");
        }
    }
    public async Task<ApiResponse<Cart>> RemoveItemAsync(
    string userId, string productId)
    {
        var response = new ApiResponse<Cart>();
        try
        {
            if (!ObjectId.TryParse(userId, out var userObjectId))
                return response.ErrorResponse("Invalid user ID");
            if (!ObjectId.TryParse(productId, out _))
                return response.ErrorResponse("Invalid product ID");
            var user = await _context.Users
                .Find(u => u.Id == userObjectId && u.IsActive)
                .FirstOrDefaultAsync();
            if (user is null)
                return response.ErrorResponse("User not found");
            var cart = await _context.Cart
                .Find(c => c.UserId == userId)
                .FirstOrDefaultAsync();
            if (cart is null ||
                !cart.Items.Any(item => item.ProductId == productId))
            {
                return response.ErrorResponse("Cart item not found");
            }
            var filter = Builders<Cart>.Filter.Eq(c => c.UserId, userId);
            var update = Builders<Cart>.Update
                .PullFilter(
                    c => c.Items,
                    item => item.ProductId == productId
                )
                .Set(c => c.UpdatedAt, DateTime.UtcNow);
            var result = await _context.Cart.UpdateOneAsync(filter, update);
            if (result.MatchedCount == 0 || result.ModifiedCount == 0)
                return response.ErrorResponse("Failed to remove cart item");
            var updatedCart = await _context.Cart
                .Find(c => c.UserId == userId)
                .FirstOrDefaultAsync();

            response = ApiResponse<Cart>.SuccessResponse(
                updatedCart,
                "Product removed from cart successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to remove cart item");
        }
    }
    public async Task<ApiResponse<bool>> ClearCartAsync(string userId)
    {
        var response = new ApiResponse<bool>();
        try
        {
            if (!ObjectId.TryParse(userId, out var userObjectId))
                return response.ErrorResponse("Invalid user ID");
            var user = await _context.Users
                .Find(u => u.Id == userObjectId && u.IsActive)
                .FirstOrDefaultAsync();
            if (user is null)
                return response.ErrorResponse("User not found");
            var update = Builders<Cart>.Update
                .Set(c => c.Items, new List<CartItem>())
                .Set(c => c.UpdatedAt, DateTime.UtcNow);
            var result = await _context.Cart.UpdateOneAsync(
                c => c.UserId == userId,
                update
            );
            if (result.MatchedCount == 0)
                return response.ErrorResponse("Cart not found");
            response = ApiResponse<bool>.SuccessResponse(
                true,
                "Cart cleared successfully"
            );
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to clear cart");
        }
    }
}