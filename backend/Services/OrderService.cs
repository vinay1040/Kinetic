using backend.data;
using backend.DTOs.Admin;
using backend.DTOs.Common;
using backend.DTOs.Orders;
using backend.Models;
using backend.Models.Inventory;
using backend.Models.Orders;
using MongoDB.Bson;
using MongoDB.Driver;

public class OrderService
{
    private readonly MongoDbContext _context;

    public OrderService(MongoDbContext context)
    {
        _context = context;
    }
    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id.ToString(),
            UserId = order.UserId,

            Items = order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                ProductTitle = item.ProductTitle,
                Thumbnail = item.Thumbnail,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                LineTotal = item.LineTotal
            }).ToList(),

            ShippingAddress = new ShippingAddressResponse
            {
                FullName = order.ShippingAddress.FullName,
                Phone = order.ShippingAddress.Phone,
                AddressLine1 = order.ShippingAddress.AddressLine1,
                AddressLine2 = order.ShippingAddress.AddressLine2,
                City = order.ShippingAddress.City,
                State = order.ShippingAddress.State,
                PostalCode = order.ShippingAddress.PostalCode,
                Country = order.ShippingAddress.Country
            },

            Subtotal = order.Subtotal,
            ShippingCost = order.ShippingCost,
            Total = order.Total,
            Status = (int)order.Status,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };
    }
    public async Task<ApiResponse<List<OrderResponse>>> GetAllOrderAsync()
    {
        var response = new ApiResponse<List<OrderResponse>>();
        try
        {
            var orders = await _context.Order
                .Find(_ => true)
                .SortByDescending(order => order.CreatedAt)
                .ToListAsync();
            var orderResponses = orders
                .Select(MapToResponse)
                .ToList();
            return ApiResponse<List<OrderResponse>>.SuccessResponse(
                orderResponses,
                "Orders retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve orders");
        }
    }

    public async Task<ApiResponse<List<OrderResponse>>> GetOrdersAsync(string userId)
    {
        var response = new ApiResponse<List<OrderResponse>>();
        try
        {
            var orders = await _context.Order
                .Find(o => o.UserId == userId)
                .SortByDescending(order => order.CreatedAt)
                .ToListAsync();
            var orderResponses = orders
                .Select(MapToResponse)
                .ToList();
            return ApiResponse<List<OrderResponse>>.SuccessResponse(
                orderResponses,
                "Your orders retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve your orders");
        }
    }
    public async Task<ApiResponse<OrderResponse>> GetOrderByIdAsync(string userId, string orderId)
    {
        var response = new ApiResponse<OrderResponse>();

        try
        {
            if (!ObjectId.TryParse(orderId, out var orderObjectId))
                return response.ErrorResponse("Invalid Order ID.");

            var order = await _context.Order
                .Find(o =>
                    o.Id == orderObjectId &&
                    o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order is null)
                return response.ErrorResponse("Order not found.");

            return ApiResponse<OrderResponse>.SuccessResponse(
                MapToResponse(order),
                "Order retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve order");
        }
    }

    public async Task<ApiResponse<OrderResponse>> CreateOrderAsync(
        string userId,
        OrderRequest request)
    {
        var response = new ApiResponse<OrderResponse>();

        using var session = await _context.Client.StartSessionAsync();
        session.StartTransaction();

        bool transactionCommitted = false;

        try
        {
            if (!ObjectId.TryParse(request.ShippingAddressId, out var shippingAddressObjectId))
                return response.ErrorResponse("Invalid shipping address ID.");

            var user = await _context.Users
                .Find(session, u => u.Id == userId && u.IsActive)
                .FirstOrDefaultAsync();

            if (user is null)
                return response.ErrorResponse("User not found or inactive.");

            var address = user.Addresses.Find(
                a => a.Id == shippingAddressObjectId);

            if (address is null)
                return response.ErrorResponse("Shipping address not found.");

            var cart = await _context.Cart
                .Find(session, c => c.UserId == userId)
                .FirstOrDefaultAsync();

            if (cart is null || cart.Items.Count == 0)
                return response.ErrorResponse("Your cart is empty.");

            var orderItems = new List<OrderItem>();
            var orderId = ObjectId.GenerateNewId();

            foreach (var cartItem in cart.Items)
            {
                if (cartItem.Quantity <= 0 ||
                    !ObjectId.TryParse(cartItem.ProductId, out var productId))
                {
                    return response.ErrorResponse("Invalid cart item.");
                }

                var product = await _context.Products
                    .Find(session, p => p.Id == productId && p.IsDeleted != true)
                    .FirstOrDefaultAsync();

                if (product is null)
                    return response.ErrorResponse("Product not found.");

                if (!product.DiscountPrice.HasValue ||
                    product.DiscountPrice.Value <= 0)
                {
                    return response.ErrorResponse("Invalid product price.");
                }

                var unitPrice = product.DiscountPrice.Value;

                var inventoryFilter =
                    Builders<Inventory>.Filter.And(
                        Builders<Inventory>.Filter.Eq(
                            item => item.ProductId,
                            productId),

                        new BsonDocumentFilterDefinition<Inventory>(
                            new BsonDocument(
                                "$expr",
                                new BsonDocument(
                                    "$gte",
                                    new BsonArray
                                    {
                                    new BsonDocument(
                                        "$subtract",
                                        new BsonArray
                                        {
                                            "$OnHandQuantity",
                                            "$ReservedQuantity"
                                        }),

                                    cartItem.Quantity
                                    })))
                    );

                var inventoryUpdate =
                    Builders<Inventory>.Update
                        .Inc(
                            item => item.ReservedQuantity,
                            cartItem.Quantity)
                        .Set(
                            item => item.UpdatedAt,
                            DateTime.UtcNow);

                var option = new FindOneAndUpdateOptions<Inventory>
                {
                    ReturnDocument = ReturnDocument.After
                };

                var updatedInventory =
                    await _context.Inventory.FindOneAndUpdateAsync(
                        session,
                        inventoryFilter,
                        inventoryUpdate,
                        option);

                if (updatedInventory is null)
                    return response.ErrorResponse(
                        $"Insufficient stock for {product.Name}.");

                var inventoryTransaction = new InventoryTransaction
                {
                    ProductId = productId,
                    Type = InventoryTransactionType.Reserved,

                    OnHandChange = 0,
                    ReservedChange = cartItem.Quantity,

                    OnHandAfter = updatedInventory.OnHandQuantity,
                    ReservedAfter = updatedInventory.ReservedQuantity,

                    Reason = "Order reservation",
                    ReferenceId = orderId,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.InventoryTransaction.InsertOneAsync(
                    session,
                    inventoryTransaction);

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id.ToString(),
                    ProductTitle = product.Name,
                    Thumbnail = product.Image,
                    UnitPrice = unitPrice,
                    Quantity = cartItem.Quantity,
                    LineTotal = unitPrice * cartItem.Quantity
                });
            }

            var subtotal = orderItems.Sum(item => item.LineTotal);

            var shippingAddress = new ShippingAddress
            {
                FullName = user.Name,
                Phone = user.Phone,
                AddressLine1 = address.AddressLine1,
                AddressLine2 = address.AddressLine2,
                City = address.City,
                State = address.State,
                PostalCode = address.PostalCode,
                Country = address.Country
            };

            var order = new Order
            {
                Id = orderId,
                UserId = userId,
                Items = orderItems,
                ShippingAddress = shippingAddress,
                Subtotal = subtotal,
                ShippingCost = 0m,
                Total = subtotal,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Order.InsertOneAsync(
                session,
                order);

            var cartUpdate = Builders<Cart>.Update
                .Set(c => c.Items, new List<CartItem>())
                .Set(c => c.UpdatedAt, DateTime.UtcNow);

            await _context.Cart.UpdateOneAsync(
                session,
                c => c.UserId == userId,
                cartUpdate);

            await session.CommitTransactionAsync();

            transactionCommitted = true;

            return ApiResponse<OrderResponse>.SuccessResponse(
                MapToResponse(order),
                "Order created successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to create order.");
        }
        finally
        {
            if (!transactionCommitted && session.IsInTransaction)
            {
                await session.AbortTransactionAsync();
            }
        }
    }

    public async Task<ApiResponse<OrderResponse>> ConfirmOrderAsync(string orderId)
    {
        var response = new ApiResponse<OrderResponse>();

        try
        {
            if (!ObjectId.TryParse(orderId, out var orderObjectId))
                return response.ErrorResponse("Invalid Order ID.");

            using var session = await _context.Client.StartSessionAsync();
            session.StartTransaction();

            var committed = false;

            try
            {
                var order = await _context.Order
                    .Find(session, o => o.Id == orderObjectId)
                    .FirstOrDefaultAsync();

                if (order is null)
                    return response.ErrorResponse("Order not found.");

                if (order.Status != OrderStatus.Pending)
                    return response.ErrorResponse("Only pending orders can be confirmed.");

                foreach (var item in order.Items)
                {
                    if (!ObjectId.TryParse(item.ProductId, out var productObjectId))
                        return response.ErrorResponse("Invalid Product ID in order.");

                    var filter = Builders<Inventory>.Filter.And(
                        Builders<Inventory>.Filter.Eq(
                            inventory => inventory.ProductId, productObjectId),
                        Builders<Inventory>.Filter.Gte(
                            inventory => inventory.ReservedQuantity, item.Quantity),
                        Builders<Inventory>.Filter.Gte(
                            inventory => inventory.OnHandQuantity, item.Quantity));

                    var update = Builders<Inventory>.Update
                        .Inc(inventory => inventory.OnHandQuantity, -item.Quantity)
                        .Inc(inventory => inventory.ReservedQuantity, -item.Quantity)
                        .Set(inventory => inventory.UpdatedAt, DateTime.UtcNow);

                    var option = new FindOneAndUpdateOptions<Inventory>
                    {
                        ReturnDocument = ReturnDocument.After
                    };

                    var updatedInventory = await _context.Inventory.FindOneAndUpdateAsync(
                        session, filter, update, option);

                    if (updatedInventory is null)
                        return response.ErrorResponse(
                            "Unable to confirm order because inventory reservation is invalid.");

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = productObjectId,
                        Type = InventoryTransactionType.Sale,
                        OnHandChange = -item.Quantity,
                        ReservedChange = -item.Quantity,
                        OnHandAfter = updatedInventory.OnHandQuantity,
                        ReservedAfter = updatedInventory.ReservedQuantity,
                        Reason = "Order confirmed",
                        ReferenceId = order.Id,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _context.InventoryTransaction.InsertOneAsync(
                        session, inventoryTransaction);
                }

                var orderUpdate = Builders<Order>.Update
                    .Set(o => o.Status, OrderStatus.Confirmed)
                    .Set(o => o.UpdatedAt, DateTime.UtcNow);

                var orderResult = await _context.Order.UpdateOneAsync(
                    session,
                    o => o.Id == orderObjectId &&
                         o.Status == OrderStatus.Pending,
                    orderUpdate);

                if (orderResult.ModifiedCount != 1)
                    return response.ErrorResponse("Order status could not be updated.");

                await session.CommitTransactionAsync();
                committed = true;

                order.Status = OrderStatus.Confirmed;
                order.UpdatedAt = DateTime.UtcNow;

                return ApiResponse<OrderResponse>.SuccessResponse(
                    MapToResponse(order),
                    "Order confirmed successfully");
            }
            finally
            {
                if (!committed && session.IsInTransaction)
                    await session.AbortTransactionAsync();
            }
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to confirm order");
        }
    }
    public async Task<ApiResponse<OrderResponse>> UpdateAdminOrderStatusAsync(string orderId, OrderStatus newStatus)
    {
        var response = new ApiResponse<OrderResponse>();
        try
        {
            if (!ObjectId.TryParse(orderId, out var orderObjectId))
                return response.ErrorResponse("Invalid Order ID.");
            var order = await _context.Order
                .Find(o => o.Id == orderObjectId)
                .FirstOrDefaultAsync();
            if (order is null)
                return response.ErrorResponse("Order not found.");
            var isValidTransition =
                (order.Status == OrderStatus.Confirmed &&
                 newStatus == OrderStatus.Processing) ||
                (order.Status == OrderStatus.Processing &&
                 newStatus == OrderStatus.Shipped) ||
                (order.Status == OrderStatus.Shipped &&
                 newStatus == OrderStatus.Delivered);
            if (!isValidTransition)
                return response.ErrorResponse("Invalid order status transition.");
            var filter = Builders<Order>.Filter.And(
                Builders<Order>.Filter.Eq(o => o.Id, orderObjectId),
                Builders<Order>.Filter.Eq(o => o.Status, order.Status)
            );
            var update = Builders<Order>.Update
                .Set(o => o.Status, newStatus)
                .Set(o => o.UpdatedAt, DateTime.UtcNow);
            var options = new FindOneAndUpdateOptions<Order>
            {
                ReturnDocument = ReturnDocument.After
            };
            var updatedOrder = await _context.Order.FindOneAndUpdateAsync(
                filter,
                update,
                options);
            if (updatedOrder is null)
                return response.ErrorResponse("Order status could not be updated.");
            return ApiResponse<OrderResponse>.SuccessResponse(MapToResponse(updatedOrder), "Order status updated successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to update order status");
        }
    }
    public async Task<ApiResponse<OrderResponse>> CancelOrderAsync(string orderId, string? requestingUserId = null)
    {
        var response = new ApiResponse<OrderResponse>();

        try
        {
            if (!ObjectId.TryParse(orderId, out var orderObjectId))
                return response.ErrorResponse("Invalid Order ID.");

            using var session = await _context.Client.StartSessionAsync();
            session.StartTransaction();

            var committed = false;

            try
            {
                var filter = Builders<Order>.Filter.And(
                    Builders<Order>.Filter.Eq(o => o.Id, orderObjectId),
                    Builders<Order>.Filter.In(
                        o => o.Status,
                        new[] { OrderStatus.Pending, OrderStatus.Confirmed }),
                    requestingUserId is null
                        ? Builders<Order>.Filter.Empty
                        : Builders<Order>.Filter.Eq(o => o.UserId, requestingUserId));

                var order = await _context.Order
                    .Find(session, filter)
                    .FirstOrDefaultAsync();

                if (order is null)
                    return response.ErrorResponse(
                        "Order not found or cannot be cancelled.");

                foreach (var item in order.Items)
                {
                    if (!ObjectId.TryParse(item.ProductId, out var productObjectId))
                        return response.ErrorResponse("Invalid Product ID in order.");

                    var inventoryFilter = Builders<Inventory>.Filter.Eq(
                        inventory => inventory.ProductId,
                        productObjectId);

                    var inventoryUpdate = Builders<Inventory>.Update
                        .Set(inventory => inventory.UpdatedAt, DateTime.UtcNow);

                    if (order.Status == OrderStatus.Pending)
                    {
                        inventoryFilter = Builders<Inventory>.Filter.And(
                            inventoryFilter,
                            Builders<Inventory>.Filter.Gte(
                                inventory => inventory.ReservedQuantity,
                                item.Quantity));

                        inventoryUpdate = inventoryUpdate.Inc(
                            inventory => inventory.ReservedQuantity,
                            -item.Quantity);
                    }
                    else if (order.Status == OrderStatus.Confirmed)
                    {
                        inventoryUpdate = inventoryUpdate.Inc(
                            inventory => inventory.OnHandQuantity,
                            item.Quantity);
                    }

                    var inventoryOption = new FindOneAndUpdateOptions<Inventory>
                    {
                        ReturnDocument = ReturnDocument.After
                    };

                    var updatedInventory = await _context.Inventory.FindOneAndUpdateAsync(
                        session,
                        inventoryFilter,
                        inventoryUpdate,
                        inventoryOption);

                    if (updatedInventory is null)
                        return response.ErrorResponse(
                            "Unable to cancel order because inventory could not be updated.");

                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = productObjectId,
                        OnHandAfter = updatedInventory.OnHandQuantity,
                        ReservedAfter = updatedInventory.ReservedQuantity,
                        ReferenceId = order.Id,
                        CreatedAt = DateTime.UtcNow
                    };

                    if (order.Status == OrderStatus.Pending)
                    {
                        inventoryTransaction.Type =
                            InventoryTransactionType.ReservationReleased;
                        inventoryTransaction.OnHandChange = 0;
                        inventoryTransaction.ReservedChange = -item.Quantity;
                        inventoryTransaction.Reason =
                            "Order cancelled - reservation released";
                    }
                    else if (order.Status == OrderStatus.Confirmed)
                    {
                        inventoryTransaction.Type =
                            InventoryTransactionType.StockRestored;
                        inventoryTransaction.OnHandChange = item.Quantity;
                        inventoryTransaction.ReservedChange = 0;
                        inventoryTransaction.Reason =
                            "Order cancelled - stock restored";
                    }

                    await _context.InventoryTransaction.InsertOneAsync(
                        session,
                        inventoryTransaction);
                }

                var orderFilter = Builders<Order>.Filter.And(
                    Builders<Order>.Filter.Eq(o => o.Id, orderObjectId),
                    Builders<Order>.Filter.Eq(o => o.Status, order.Status)
                );

                var orderUpdate = Builders<Order>.Update
                    .Set(o => o.Status, OrderStatus.Cancelled)
                    .Set(o => o.UpdatedAt, DateTime.UtcNow);

                var orderResult = await _context.Order.UpdateOneAsync(
                    session,
                    orderFilter,
                    orderUpdate);

                if (orderResult.ModifiedCount != 1)
                    return response.ErrorResponse("Order cancellation failed.");

                await session.CommitTransactionAsync();
                committed = true;

                order.Status = OrderStatus.Cancelled;
                order.UpdatedAt = DateTime.UtcNow;

                return ApiResponse<OrderResponse>.SuccessResponse(
                    MapToResponse(order),
                    "Order cancelled successfully");
            }
            finally
            {
                if (!committed && session.IsInTransaction)
                    await session.AbortTransactionAsync();
            }
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to cancel order");
        }
    }
    public async Task<ApiResponse<OrderResponse>> UpdateOrderStatusAsync(string orderId, OrderStatus status, string userId, bool isAdmin)
    {
        var response = new ApiResponse<OrderResponse>();
        try
        {
            switch (status)
            {
                case OrderStatus.Confirmed:
                    if (!isAdmin)
                        return response.ErrorResponse(
                            "Only admins can confirm orders.");

                    return await ConfirmOrderAsync(orderId);

                case OrderStatus.Cancelled:
                    return await CancelOrderAsync(orderId, userId);

                case OrderStatus.Processing:
                case OrderStatus.Shipped:
                case OrderStatus.Delivered:
                    if (!isAdmin)
                        return response.ErrorResponse(
                            "Only admins can update order status.");

                    return await UpdateAdminOrderStatusAsync(
                        orderId,
                        status);

                default:
                    return response.ErrorResponse("Invalid order status.");
            }
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to update order status");
        }
    }
    public async Task<ApiResponse<List<MonthlyRevenueResponse>>> GetMonthlyRevenueResponsesAsync()
    {
        var response = new ApiResponse<List<MonthlyRevenueResponse>>();
        try
        {
            var monthlyRevenue = await _context.Order
                .Aggregate()
                .Match(order => order.Status != OrderStatus.Cancelled)
                .Group(
                    order => new
                    {
                        order.CreatedAt.Year,
                        order.CreatedAt.Month
                    },
                    group => new MonthlyRevenueResponse
                    {
                        Year = group.Key.Year,
                        Month = group.Key.Month,
                        Revenue = group.Sum(order => order.Total)
                    })
                .SortBy(result => result.Year)
                .ThenBy(result => result.Month)
                .ToListAsync();

            return ApiResponse<List<MonthlyRevenueResponse>>.SuccessResponse(
                monthlyRevenue,
                "Monthly revenue retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse(
                "Failed to retrieve monthly revenue");
        }
    }
    public async Task<ApiResponse<AdminDashboardResponse>> GetAdminDashboardAsync()
    {
        var response = new ApiResponse<AdminDashboardResponse>();
        try
        {
            var totalOrders = (int)await _context.Order.CountDocumentsAsync(
                FilterDefinition<Order>.Empty
            );
            var validOrdersFilter = Builders<Order>.Filter.Ne(
                order => order.Status,
                OrderStatus.Cancelled
            );
            var revenueSummary = await _context.Order
                .Aggregate()
                .Match(validOrdersFilter)
                .Group(
                    _ => 1,
                    group => new
                    {
                        TotalRevenue = group.Sum(order => order.Total),
                        OrderCount = group.Count()
                    })
                .FirstOrDefaultAsync();
            var totalRevenue = revenueSummary?.TotalRevenue ?? 0m;
            var validOrderCount = revenueSummary?.OrderCount ?? 0;
            var averageOrderValue = validOrderCount > 0
                ? totalRevenue / validOrderCount
                : 0m;
            var totalCustomers = (int)await _context.Users.CountDocumentsAsync(
                user => user.Role == UserRole.Customer && user.IsActive
            );
            var dashboard = new AdminDashboardResponse
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                TotalCustomers = totalCustomers,
                AverageOrderValue = averageOrderValue
            };
            return ApiResponse<AdminDashboardResponse>.SuccessResponse(
                dashboard,
                "Admin dashboard retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse(
                "Failed to retrieve admin dashboard");
        }
    }
    public async Task<ApiResponse<List<CategoryRevenueResponse>>> GetCategoryRevenueResponsesAsync()
    {
        var response = new ApiResponse<List<CategoryRevenueResponse>>();
        try
        {
            var validOrders = await _context.Order
                .Find(order => order.Status != OrderStatus.Cancelled)
                .ToListAsync();
            var productIds = validOrders
                .SelectMany(order => order.Items)
                .Select(item => item.ProductId)
                .Where(id => ObjectId.TryParse(id, out _))
                .Select(ObjectId.Parse)
                .Distinct()
                .ToList();
            if (productIds.Count == 0)
                return ApiResponse<List<CategoryRevenueResponse>>.SuccessResponse(new List<CategoryRevenueResponse>(), "No category revenue data available");
            var products = await _context.Products
                .Find(product => productIds.Contains(product.Id))
                .ToListAsync();
            var productCategories = products.ToDictionary(
                product => product.Id.ToString(),
                product => product.MainCategory);
            var categoryRevenue = validOrders
                .SelectMany(order => order.Items)
                .Where(item => productCategories.ContainsKey(item.ProductId))
                .GroupBy(
                    item => productCategories[item.ProductId],
                    StringComparer.OrdinalIgnoreCase)
                .Select(group => new
                {
                    Category = group.Key,
                    Revenue = group.Sum(item => item.LineTotal)
                })
                .ToList();
            var totalRevenue = categoryRevenue.Sum(item => item.Revenue);
            if (totalRevenue <= 0)
                return ApiResponse<List<CategoryRevenueResponse>>.SuccessResponse(
                    new List<CategoryRevenueResponse>(),
                    "No category revenue data available");
            var result = categoryRevenue
                .Select(item => new CategoryRevenueResponse
                {
                    Category = item.Category,
                    Revenue = item.Revenue,
                    Percentage = Math.Round(
                        item.Revenue / totalRevenue * 100,
                        2)
                })
                .OrderByDescending(item => item.Revenue)
                .ToList();
            return ApiResponse<List<CategoryRevenueResponse>>.SuccessResponse(
                result,
                "Category revenue retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse(
                "Failed to retrieve category revenue");
        }
    }
    public async Task<ApiResponse<OrderDetailResponse>> GetAdminOrderByIdAsync(string orderId)
    {
        var response = new ApiResponse<OrderDetailResponse>();
        try
        {
            if (!ObjectId.TryParse(orderId, out var orderObjectId))
                return response.ErrorResponse("Invalid Order ID.");
            var order = await _context.Order
                .Find(o => o.Id == orderObjectId)
                .FirstOrDefaultAsync();
            if (order is null)
                return response.ErrorResponse("Order not found.");
            User? customer = null;
            if (!string.IsNullOrWhiteSpace(order.UserId))
            {
                customer = await _context.Users
                    .Find(u => u.Id == order.UserId)
                    .FirstOrDefaultAsync();
            }
            var result = new OrderDetailResponse
            {
                Order = MapToResponse(order),
                CustomerName = customer?.Name ?? string.Empty,
                CustomerEmail = customer?.Phone ?? string.Empty
            };
            return ApiResponse<OrderDetailResponse>.SuccessResponse(
                result,
                "Order details retrieved successfully");
        }
        catch (Exception)
        {
            return response.ErrorResponse(
                "Failed to retrieve order details");
        }
    }
}