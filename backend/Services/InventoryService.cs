using backend.data;
using backend.DTOs.Common;
using backend.Models.Inventory;
using MongoDB.Bson;
using MongoDB.Driver;

namespace backend.Services;

public class InventoryService
{
    private readonly MongoDbContext _context;
    public InventoryService(MongoDbContext context)
    {
        _context = context;
    }
    public async Task<ApiResponse<Inventory>> GetInventorybyProductIdAsync(string productId)
    {
        var response = new ApiResponse<Inventory>();

        try
        {
            if (!ObjectId.TryParse(productId, out var productObjectId))
                return response.ErrorResponse("Invalid product ID");

            var inventory = await _context.Inventory
                .Find(item => item.ProductId == productObjectId)
                .FirstOrDefaultAsync();

            if (inventory is null)
                return response.ErrorResponse("Inventory not found");

            response = ApiResponse<Inventory>.SuccessResponse(
                inventory,
                "Inventory retrieved successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve inventory");
        }
    }
    public async Task<ApiResponse<Inventory>> InitializeInventoryAsync(string productId, int onHandQuantity, int reorderLevel = 5)
    {
        var response = new ApiResponse<Inventory>();
        try
        {
            if (!ObjectId.TryParse(productId, out var productObjectId))
                return response.ErrorResponse("Invalid Product ID");
            if (onHandQuantity < 0)
                return response.ErrorResponse("Stock cannot be negative.");
            if (reorderLevel < 0)
                return response.ErrorResponse("Reorder level cannot be negative.");
            using var session = await _context.Client.StartSessionAsync();
            session.StartTransaction();
            bool committed = false;
            try
            {
                var productExists = await _context.Products
                    .Find(session, p => p.Id == productObjectId)
                    .AnyAsync();
                if (!productExists)
                    return response.ErrorResponse("Product not found.");
                var existingInventory = await _context.Inventory
                    .Find(session, item => item.ProductId == productObjectId)
                    .FirstOrDefaultAsync();
                if (existingInventory is not null)
                    return response.ErrorResponse(
                        "Inventory has already been initialized for this product.");
                var inventory = new Inventory
                {
                    ProductId = productObjectId,
                    OnHandQuantity = onHandQuantity,
                    ReservedQuantity = 0,
                    ReorderLevel = reorderLevel,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _context.Inventory.InsertOneAsync(session, inventory);
                var transaction = new InventoryTransaction
                {
                    ProductId = productObjectId,
                    Type = InventoryTransactionType.InitialStock,
                    OnHandChange = onHandQuantity,
                    ReservedChange = 0,
                    OnHandAfter = onHandQuantity,
                    ReservedAfter = 0,
                    Reason = "Initial inventory setup",
                    CreatedAt = DateTime.UtcNow
                };
                await _context.InventoryTransaction.InsertOneAsync(
                    session, transaction);
                await session.CommitTransactionAsync();
                committed = true;

                return ApiResponse<Inventory>.SuccessResponse(
                    inventory,
                    "Inventory initialized successfully");
            }
            finally
            {
                if (!committed && session.IsInTransaction)
                    await session.AbortTransactionAsync();
            }
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to initialize inventory");
        }
    }

    public async Task<Inventory?> HasAvailableQuantity(string productId, int requestQuantity)
    {
        if (requestQuantity <= 0 ||
            !ObjectId.TryParse(productId, out var productObjectId))
        {
            return null;
        }
        var filters = Builders<Inventory>.Filter.And(Builders<Inventory>.Filter.Eq(
                item => item.ProductId, productObjectId),
            Builders<Inventory>.Filter.Gte(
                item => item.OnHandQuantity, requestQuantity),
            new BsonDocumentFilterDefinition<Inventory>(new BsonDocument
            {
                {
                    "$expr",
                    new BsonDocument("$lte", new BsonArray
                    {
                        "$ReservedQuantity",
                        new BsonDocument("$subtract", new BsonArray
                        {
                            "$OnHandQuantity",
                            requestQuantity
                        })
                    })
                }
            }));

        return await _context.Inventory.Find(filters).FirstOrDefaultAsync();
    }
    public async Task<ApiResponse<Inventory>> ReceiveStockAsync(string productId, int quantity, string reason)
    {
        var response = new ApiResponse<Inventory>();
        try
        {
            if (!ObjectId.TryParse(productId, out var productObjectId))
                return response.ErrorResponse("Invalid Product ID.");
            if (quantity <= 0)
                return response.ErrorResponse("Received quantity must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reason))
                return response.ErrorResponse("A reason is required.");

            using var session = await _context.Client.StartSessionAsync();
            session.StartTransaction();
            var committed = false;
            try
            {
                var filter = Builders<Inventory>.Filter
                    .Eq(item => item.ProductId, productObjectId);
                var update = Builders<Inventory>.Update
                    .Inc(item => item.OnHandQuantity, quantity)
                    .Set(item => item.UpdatedAt, DateTime.UtcNow);
                var options = new FindOneAndUpdateOptions<Inventory>
                {
                    ReturnDocument = ReturnDocument.After
                };
                var inventory = await _context.Inventory.FindOneAndUpdateAsync(
                    session,
                    filter,
                    update,
                    options);
                if (inventory is null)
                    return response.ErrorResponse(
                        "Inventory has not been initialized for this product.");
                var transaction = new InventoryTransaction
                {
                    ProductId = productObjectId,
                    Type = InventoryTransactionType.StockReceived,
                    OnHandChange = quantity,
                    ReservedChange = 0,
                    OnHandAfter = inventory.OnHandQuantity,
                    ReservedAfter = inventory.ReservedQuantity,
                    Reason = reason.Trim(),
                    CreatedAt = DateTime.UtcNow
                };
                await _context.InventoryTransaction.InsertOneAsync(
                    session,
                    transaction);

                await session.CommitTransactionAsync();
                committed = true;
                return ApiResponse<Inventory>.SuccessResponse(
                    inventory,
                    "Stock received successfully");
            }
            finally
            {
                if (!committed && session.IsInTransaction)
                    await session.AbortTransactionAsync();
            }
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to receive stock");
        }
    }
    public async Task<ApiResponse<List<Inventory>>> GetLowStockAsync()
    {
        var response = new ApiResponse<List<Inventory>>();
        try
        {
            var filter = new BsonDocumentFilterDefinition<Inventory>(
                BsonDocument.Parse("""
            {
                "$expr": {
                    "$lte": [
                        {
                            "$subtract": [
                                "$OnHandQuantity",
                                "$ReservedQuantity"
                            ]
                        },
                        "$ReorderLevel"
                    ]
                }
            }
            """)
            );
            var inventory = await _context.Inventory
                .Find(filter)
                .ToListAsync();

            return ApiResponse<List<Inventory>>.SuccessResponse(
                inventory,
                "Low stock inventory retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse(
                "Failed to retrieve low stock inventory");
        }
    }
    public async Task<ApiResponse<Inventory>> AdjustStockAsync(string productId, int quantityChange, string reason)
    {
        var response = new ApiResponse<Inventory>();
        try
        {
            if (!ObjectId.TryParse(productId, out var productObjectId))
                return response.ErrorResponse("Invalid Product ID.");

            if (quantityChange == 0)
                return response.ErrorResponse("Quantity change cannot be zero.");

            if (string.IsNullOrWhiteSpace(reason))
                return response.ErrorResponse("A reason is required.");

            using var session = await _context.Client.StartSessionAsync();

            session.StartTransaction();

            var committed = false;

            try
            {
                var filter = new BsonDocumentFilterDefinition<Inventory>(
                    BsonDocument.Parse($$"""
                {
                    "ProductId": {{productObjectId.ToJson()}},
                    "$expr": {
                        "$gte": [
                            {
                                "$add": [
                                    "$OnHandQuantity",
                                    {{quantityChange}}
                                ]
                            },
                            "$ReservedQuantity"
                        ]
                    }
                }
                """));

                var update = Builders<Inventory>.Update
                    .Inc(item => item.OnHandQuantity, quantityChange)
                    .Set(item => item.UpdatedAt, DateTime.UtcNow);

                var options = new FindOneAndUpdateOptions<Inventory>
                {
                    ReturnDocument = ReturnDocument.After
                };

                var inventory = await _context.Inventory.FindOneAndUpdateAsync(
                    session,
                    filter,
                    update,
                    options);

                if (inventory is null)
                    return response.ErrorResponse(
                        "Inventory not found, or adjustment would reduce stock below reserved quantity.");

                var transaction = new InventoryTransaction
                {
                    ProductId = productObjectId,
                    Type = InventoryTransactionType.Adjustment,
                    OnHandChange = quantityChange,
                    ReservedChange = 0,
                    OnHandAfter = inventory.OnHandQuantity,
                    ReservedAfter = inventory.ReservedQuantity,
                    Reason = reason.Trim(),
                    CreatedAt = DateTime.UtcNow
                };

                await _context.InventoryTransaction.InsertOneAsync(
                    session,
                    transaction);

                await session.CommitTransactionAsync();

                committed = true;

                return ApiResponse<Inventory>.SuccessResponse(
                    inventory,
                    "Stock adjusted successfully");
            }
            finally
            {
                if (!committed && session.IsInTransaction)
                    await session.AbortTransactionAsync();
            }
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to adjust stock");
        }
    }
    public async Task<ApiResponse<List<InventoryTransaction>>> GetTransactionHistoryAsync(string productId, int pageNumber = 1, int pageSize = 20)
    {
        var response = new ApiResponse<List<InventoryTransaction>>();
        try
        {
            if (!ObjectId.TryParse(productId, out var productObjectId))
                throw new ArgumentException("Invalid Product ID.");

            if (pageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(pageNumber));

            if (pageSize < 1 || pageSize > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(pageSize),
                    "Page size must be between 1 and 100.");

            var filter = Builders<InventoryTransaction>.Filter
                .Eq(item => item.ProductId, productObjectId);
            var transactions = await _context.InventoryTransaction
                      .Find(filter)
                      .SortByDescending(item => item.CreatedAt)
                      .Skip((pageNumber - 1) * pageSize)
                      .Limit(pageSize)
                      .ToListAsync();

            return ApiResponse<List<InventoryTransaction>>.SuccessResponse(
                transactions,
                "Inventory transaction history retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve transaction history");
        }
    }
}