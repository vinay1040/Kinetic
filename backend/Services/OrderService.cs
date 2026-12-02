using backend.data;
using backend.DTOs.Admin;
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
    public async Task<OrderResponse?> CreateOrderAsync(
        string userId,
        OrderRequest request)
    {
        using var session = await _context.Client.StartSessionAsync();

        session.StartTransaction();

        bool transactionCommitted = false;

        try
        {
            if (!ObjectId.TryParse(userId, out var userObjectId) ||
                !ObjectId.TryParse(
                    request.ShippingAddressId,
                    out var shippingAddressObjectId))
            {
                return null;
            }

            var user = await _context.Users
                .Find(session, u =>
                    u.Id == userObjectId && u.IsActive)
                .FirstOrDefaultAsync();

            if (user is null)
                return null;

            var address = user.Addresses.Find(
                a => a.Id == shippingAddressObjectId);

            if (address is null)
                return null;

            var cart = await _context.Cart
                .Find(session, c => c.UserId == userId)
                .FirstOrDefaultAsync();

            if (cart is null || cart.Items.Count == 0)
                return null;

            var orderItems = new List<OrderItem>();
            var orderId = ObjectId.GenerateNewId();
            foreach (var cartItem in cart.Items)
            {
                if (cartItem.Quantity <= 0 ||
                    !ObjectId.TryParse(
                        cartItem.ProductId,
                        out var productId))
                {
                    return null;
                }

                // 1. Get the current product details.
                var product = await _context.Products
                    .Find(session, p => p.id == productId)
                    .FirstOrDefaultAsync();

                if (product is null)
                    return null;
                // A product without a price cannot be purchased.
                if (product.discount_price <= 0)
                    return null;

                var unitPrice = product.discount_price ?? 0m;
                // 2. Reserve inventory atomically.
                // Available stock = OnHandQuantity - ReservedQuantity.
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
                var updatedInventory = await _context.Inventory.FindOneAndUpdateAsync(session, inventoryFilter, inventoryUpdate, option);

                if (updatedInventory is null)
                    return null;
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
                // 3. Snapshot current server-side product details.
                orderItems.Add(new OrderItem
                {
                    ProductId = product.id.ToString(),
                    ProductTitle = product.name,
                    Thumbnail = product.image,
                    UnitPrice = unitPrice,
                    Quantity = cartItem.Quantity,
                    LineTotal = unitPrice * cartItem.Quantity
                });
            }

            var subtotal = orderItems.Sum(
                item => item.LineTotal);

            var shippingAddress = new ShippingAddress
            {
                FullName = address.FullName,
                Phone = address.Phone,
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

            // 4. Create the order in the same transaction.
            await _context.Order.InsertOneAsync(
                session,
                order);

            // 5. Clear the cart in the same transaction.
            var cartUpdate = Builders<Cart>.Update
                .Set(c => c.Items, new List<CartItem>())
                .Set(c => c.UpdatedAt, DateTime.UtcNow);

            await _context.Cart.UpdateOneAsync(
                session,
                c => c.UserId == userId,
                cartUpdate);

            // 6. Commit all changes together.
            await session.CommitTransactionAsync();

            transactionCommitted = true;

            return MapToResponse(order);
        }
        finally
        {
            if (!transactionCommitted &&
                session.IsInTransaction)
            {
                await session.AbortTransactionAsync();
            }
        }
    }
    public async Task<List<OrderResponse>> GetAllOrderAsync()
    {
        var orders = await _context.Order.Find(_ => true).SortByDescending(order => order.CreatedAt).ToListAsync();
        return orders.Select(MapToResponse).ToList();
    }

    public async Task<List<OrderResponse>> GetOrdersAsync(string userId)
    {
        var orders = await _context.Order
            .Find(o => o.UserId == userId)
            .SortByDescending(order => order.CreatedAt)
            .ToListAsync();

        return orders.Select(MapToResponse).ToList();
    }

    public async Task<OrderResponse?> GetOrderByIdAsync(string userId, string orderId)
    {
        if (!ObjectId.TryParse(
                orderId,
                out var orderObjectId))
        {
            return null;
        }

        var order = await _context.Order
    .Find(o =>
        o.Id == orderObjectId &&
        o.UserId == userId)
    .FirstOrDefaultAsync();

        return order is null ? null : MapToResponse(order);
    }

    public async Task<OrderResponse?> ConfirmOrderAsync(string orderId)
    {
        if (!ObjectId.TryParse(orderId, out var orderObjectId))
            return null;

        using var session = await _context.Client.StartSessionAsync();
        session.StartTransaction();

        var committed = false;

        try
        {
            var order = await _context.Order
                .Find(session, o => o.Id == orderObjectId)
                .FirstOrDefaultAsync();

            if (order is null || order.Status != OrderStatus.Pending)
                return null;

            // Convert each reservation into a completed stock deduction.
            foreach (var item in order.Items)
            {
                if (!ObjectId.TryParse(item.ProductId, out var productObjectId))
                    return null;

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
                    return null;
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
                    session,
                    inventoryTransaction);
            }

            var orderUpdate = Builders<Order>.Update
                .Set(o => o.Status, OrderStatus.Confirmed)
                .Set(o => o.UpdatedAt, DateTime.UtcNow);

            var orderResult = await _context.Order.UpdateOneAsync(
                session,
                o => o.Id == orderObjectId &&
                o.Status == OrderStatus.Pending,
                orderUpdate);

            if (orderResult.ModifiedCount != 1) return null;

            await session.CommitTransactionAsync();
            committed = true;

            order.Status = OrderStatus.Confirmed;
            order.UpdatedAt = DateTime.UtcNow;

            return MapToResponse(order);
        }
        finally
        {
            if (!committed && session.IsInTransaction)
                await session.AbortTransactionAsync();
        }
    }
    public async Task<OrderResponse?> UpdateAdminOrderStatusAsync(
        string orderId,
        OrderStatus newStatus)
    {
        if (!ObjectId.TryParse(orderId, out var orderObjectId))
            return null;
        var order = await _context.Order
            .Find(o => o.Id == orderObjectId)
            .FirstOrDefaultAsync();
        if (order is null)
            return null;
        var isValidTransition =
            (order.Status == OrderStatus.Confirmed &&
             newStatus == OrderStatus.Processing) ||
            (order.Status == OrderStatus.Processing &&
             newStatus == OrderStatus.Shipped) ||
            (order.Status == OrderStatus.Shipped &&
             newStatus == OrderStatus.Delivered);

        if (!isValidTransition)
            return null;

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
            options
        );

        return updatedOrder is null
            ? null
            : MapToResponse(updatedOrder);
    }
    public async Task<OrderResponse?> CancelOrderAsync(
        string orderId,
        string? requestingUserId = null)
    {
        if (!ObjectId.TryParse(orderId, out var orderObjectId))
            return null;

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
                return null;

            foreach (var item in order.Items)
            {
                if (!ObjectId.TryParse(item.ProductId, out var productObjectId))
                    return null;

                var inventoryFilter = Builders<Inventory>.Filter.Eq(inventory => inventory.ProductId, productObjectId);

                var inventoryUpdate =
                    Builders<Inventory>.Update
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
                    // Confirmation already deducted the stock.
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
                {
                    return null;
                }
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
                    inventoryTransaction.Type = InventoryTransactionType.ReservationReleased;
                    inventoryTransaction.OnHandChange = 0;
                    inventoryTransaction.ReservedChange = -item.Quantity;
                    inventoryTransaction.Reason = "Order cancelled - reservation released";
                }
                else if (order.Status == OrderStatus.Confirmed)
                {
                    inventoryTransaction.Type = InventoryTransactionType.StockRestored;
                    inventoryTransaction.OnHandChange = item.Quantity;
                    inventoryTransaction.ReservedChange = 0;
                    inventoryTransaction.Reason = "Order cancelled - stock restored";
                }

                await _context.InventoryTransaction.InsertOneAsync(
                    session,
                    inventoryTransaction);
            }
            var orderFilter = Builders<Order>.Filter.And(
                Builders<Order>.Filter.Eq((o) => o.Id, orderObjectId),
                Builders<Order>.Filter.Eq((o) => o.Status, order.Status)
            );
            var orderUpdate = Builders<Order>.Update
                .Set(o => o.Status, OrderStatus.Cancelled)
                .Set(o => o.UpdatedAt, DateTime.UtcNow);
            var orderResult = await _context.Order.UpdateOneAsync(
                session,
                orderFilter,
                orderUpdate
                );

            if (orderResult.ModifiedCount != 1)
            {
                return null;
            }

            await session.CommitTransactionAsync();
            committed = true;

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            return MapToResponse(order);
        }
        finally
        {
            if (!committed && session.IsInTransaction)
                await session.AbortTransactionAsync();
        }
    }
    public async Task<OrderResponse?> UpdateOrderStatusAsync(
        string orderId,
        OrderStatus status,
        string userId,
        bool isAdmin)
    {
        switch (status)
        {
            case OrderStatus.Confirmed:
                if (!isAdmin)
                    return null;

                return await ConfirmOrderAsync(orderId);

            case OrderStatus.Cancelled:
                return await CancelOrderAsync(orderId, userId);

            case OrderStatus.Processing:
            case OrderStatus.Shipped:
            case OrderStatus.Delivered:
                if (!isAdmin)
                    return null;

                return await UpdateAdminOrderStatusAsync(
                    orderId, status);

            default:
                return null;
        }
    }
    public async Task<List<MonthlyRevenueResponse>> GetMonthlyRevenueResponsesAsync()
    {
        var monthlyRevenue = await _context.Order
            .Aggregate()
            .Match(order => order.Status != OrderStatus.Cancelled)
            .Group(order => new
            {
                order.CreatedAt.Year,
                order.CreatedAt.Month
            },
            group => new MonthlyRevenueResponse
            {
                Year = group.Key.Year,
                Month = group.Key.Month,
                Revenue = group.Sum(order => order.Total)
            }).SortBy(result => result.Year).ThenBy(result => result.Month).ToListAsync();

        return monthlyRevenue;
    }
    public async Task<AdminDashboardResponse> GetAdminDashboardAsync()
    {
        var totalOrders = (int)await _context.Order.CountDocumentsAsync(
            FilterDefinition<Order>.Empty
        );

        var validOrdersFilter = Builders<Order>.Filter.Ne(
            order => order.Status,
            OrderStatus.Cancelled
        );

        var validOrders = await _context.Order
            .Find(validOrdersFilter)
            .ToListAsync();

        var totalRevenue = validOrders.Sum(order => order.Total);

        var totalCustomers = (int)await _context.Users.CountDocumentsAsync(
            user => user.Role == UserRole.Customer && user.IsActive
        );

        var averageOrderValue = validOrders.Count > 0
            ? totalRevenue / validOrders.Count
            : 0m;

        return new AdminDashboardResponse
        {
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            TotalCustomers = totalCustomers,
            AverageOrderValue = averageOrderValue
        };
    }
    public async Task<List<CategoryRevenueResponse>> GetCategoryRevenueResponsesAsync()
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
        {
            return new List<CategoryRevenueResponse>();
        }
        // 3. Fetch the matching products.
        var products = await _context.Products
            .Find(product => productIds.Contains(product.id))
            .ToListAsync();

        var productCategories = products.ToDictionary(product => product.id.ToString(), product => product.main_category);
        var categoryRevenue = validOrders
            .SelectMany(order => order.Items)
            .Where(item => productCategories.ContainsKey(item.ProductId))
            .GroupBy(item => productCategories[item.ProductId],
          StringComparer.OrdinalIgnoreCase)
            .Select(group => new
            {
                Category = group.Key,
                Revenue = group.Sum(item => item.LineTotal)
            })
            .ToList();
        var totalRevenue = categoryRevenue.Sum(p => p.Revenue);
        if (totalRevenue <= 0)
            return new List<CategoryRevenueResponse>();

        // 6. Calculate each category's percentage.
        return categoryRevenue
            .Select(item => new CategoryRevenueResponse
            {
                Category = item.Category,
                Revenue = item.Revenue,
                Percentage = Math.Round(
                    item.Revenue / totalRevenue * 100,
                    2
                )
            })
            .OrderByDescending(item => item.Revenue)
            .ToList();
    }
    public async Task<OrderDetailResponse?> GetAdminOrderByIdAsync(
    string orderId)
    {
        if (!ObjectId.TryParse(orderId, out var orderObjectId))
            return null;

        var order = await _context.Order
            .Find(o => o.Id == orderObjectId)
            .FirstOrDefaultAsync();

        if (order is null)
            return null;

        User? customer = null;

        if (ObjectId.TryParse(order.UserId, out var userObjectId))
        {
            customer = await _context.Users
                .Find(u => u.Id == userObjectId)
                .FirstOrDefaultAsync();
        }

        return new OrderDetailResponse
        {
            Order = MapToResponse(order),
            CustomerName = customer?.Name ?? string.Empty,
            CustomerEmail = customer?.Email ?? string.Empty
        };
    }
}