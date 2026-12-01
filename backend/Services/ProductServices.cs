using System.Globalization;
using System.Text.RegularExpressions;
using backend.data;
using backend.DTOs.Products;
using backend.Models.Products;
using MongoDB.Bson;
using MongoDB.Driver;

namespace backend.Services;

public class ProductServices
{
    private readonly MongoDbContext _context;

    public ProductServices(MongoDbContext context)
    {
        _context = context;
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.id.ToString(),
            Title = product.name,
            MainCategory = product.main_category,
            SubCategory = product.sub_category,
            Category = product.Category,
            Thumbnail = product.image,
            Images = product.images,
            Price = product.discount_price ?? 0m,
            OriginalPrice = product.actual_price ?? 0m,
            Rating = product.ratings,
            NumberOfRatings = product.no_of_ratings,
            ExternalUrl = product.link
        };
    }

    public async Task<PaginationResponse> GetProducts(
        ProductPaginationRequest request)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var filter = Builders<Product>.Filter.Empty;

        if (request.MainCategories?.Count > 0)
        {
            filter &= Builders<Product>.Filter.In(
                p => p.main_category,
                request.MainCategories);
        }
        if (request.Categories?.Count > 0)
        {
            filter &= Builders<Product>.Filter.In(
                p => p.sub_category,
                request.Categories);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = new BsonRegularExpression(
                Regex.Escape(request.Search.Trim()), "i");

            filter &= Builders<Product>.Filter.Or(
                Builders<Product>.Filter.Regex(p => p.name, search),
                Builders<Product>.Filter.Regex(p => p.main_category, search),
                Builders<Product>.Filter.Regex(p => p.sub_category, search),
                Builders<Product>.Filter.Regex(p => p.Category, search)
            );
        }
        if (request.MinRating.HasValue)
        {
            filter &= Builders<Product>.Filter.Gte(
                p => p.ratings,
                request.MinRating.Value);
        }
        var products = await _context.Products
            .Find(filter)
            .ToListAsync();
        if (request.MinPrice.HasValue)
        {
            products = products
                .Where(p => p.discount_price >= request.MinPrice.Value)
                .ToList();
        }
        if (request.MaxPrice.HasValue)
        {
            products = products
                .Where(p => p.discount_price <= request.MaxPrice.Value)
                .ToList();
        }

        products = request.SortBy?.ToLowerInvariant() switch
        {
            "price" => products.OrderBy(p => p.discount_price).ToList(),
            "rating" => products.OrderByDescending(p => p.ratings).ToList(),
            "title" => products.OrderBy(p => p.name).ToList(),
            _ => products.OrderBy(p => p.id).ToList()
        };

        if (request.SortOrder?.Equals(
            "desc", StringComparison.OrdinalIgnoreCase) == true)
        {
            products.Reverse();
        }

        var totalProducts = products.Count;

        var paginatedProducts = products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PaginationResponse
        {
            Products = [.. paginatedProducts.Select(MapToResponse)],
            Page = page,
            PageSize = pageSize,
            TotalProducts = totalProducts,
            TotalPages = (int)Math.Ceiling(
                (double)totalProducts / pageSize)
        };
    }

    public async Task<ProductLookupResult> GetProductById(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            return new ProductLookupResult
            {
                Status = ProductLookupStatus.InvalidId,
                Product = null
            };
        }

        var product = await _context.Products
            .Find(p => p.id == objectId)
            .FirstOrDefaultAsync();

        if (product is null)
        {
            return new ProductLookupResult
            {
                Status = ProductLookupStatus.NotFound,
                Product = null
            };
        }

        return new ProductLookupResult
        {
            Status = ProductLookupStatus.Found,
            Product = MapToResponse(product)
        };
    }

    public async Task<List<CategoryResponce>> GetCategories()
    {
        var categories = await _context.Products
            .Find(_ => true)
            .Project(p => new
            {
                p.main_category,
                p.sub_category
            })
            .ToListAsync();

        return [.. categories
            .Where(p =>
                !string.IsNullOrWhiteSpace(p.main_category) &&
                !string.IsNullOrWhiteSpace(p.sub_category))
            .GroupBy(p => p.main_category)
            .Select(group => new CategoryResponce
            {
                MainCategory = group.Key,
                SubCategory = [.. group
                    .Select(x => x.sub_category)
                    .Distinct()
                    .OrderBy(x => x)]
            })
            .OrderBy(x => x.MainCategory)];
    }

    public async Task<ProductResponse> CreateProduct(Product product)
    {
        await _context.Products.InsertOneAsync(product);
        return MapToResponse(product);
    }

    public async Task<bool> UpdateProduct(
        string id,
        Product updatedProduct)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return false;

        var update = Builders<Product>.Update
            .Set(p => p.name, updatedProduct.name)
            .Set(p => p.main_category, updatedProduct.main_category)
            .Set(p => p.sub_category, updatedProduct.sub_category)
            .Set(p => p.Category, updatedProduct.Category)
            .Set(p => p.image, updatedProduct.image)
            .Set(p => p.images, updatedProduct.images)
            .Set(p => p.discount_price, updatedProduct.discount_price)
            .Set(p => p.actual_price, updatedProduct.actual_price)
            .Set(p => p.ratings, updatedProduct.ratings)
            .Set(p => p.no_of_ratings, updatedProduct.no_of_ratings)
            .Set(p => p.link, updatedProduct.link);

        var result = await _context.Products.UpdateOneAsync(
            p => p.id == objectId,
            update);

        return result.IsAcknowledged && result.MatchedCount > 0;
    }

    public async Task<ProductUpdateResult> UpdateProductPartial(
        string id,
        UpdateProductRequest request)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            return new ProductUpdateResult
            {
                Status = ProductUpdateStatus.InvalidId,
                WasModified = false
            };
        }

        var updates = new List<UpdateDefinition<Product>>();

        if (request.Title is not null)
            updates.Add(Builders<Product>.Update.Set(
                p => p.name, request.Title));

        if (request.MainCategory is not null)
            updates.Add(Builders<Product>.Update.Set(
                p => p.main_category, request.MainCategory));

        if (request.SubCategory is not null)
            updates.Add(Builders<Product>.Update.Set(
                p => p.sub_category, request.SubCategory));

        if (request.Category is not null)
            updates.Add(Builders<Product>.Update.Set(
                p => p.Category, request.Category));

        if (request.Thumbnail is not null)
            updates.Add(Builders<Product>.Update.Set(
                p => p.image, request.Thumbnail));

        if (request.Images is not null)
            updates.Add(Builders<Product>.Update.Set(
                p => p.images, request.Images));

        if (request.Price.HasValue)
            updates.Add(Builders<Product>.Update.Set(
                p => p.discount_price, request.Price.Value));

        if (request.OriginalPrice.HasValue)
            updates.Add(Builders<Product>.Update.Set(
                p => p.actual_price, request.OriginalPrice.Value));

        if (request.Rating.HasValue)
            updates.Add(Builders<Product>.Update.Set(
                p => p.ratings, request.Rating.Value));

        if (request.NumberOfRatings.HasValue)
            updates.Add(Builders<Product>.Update.Set(
                p => p.no_of_ratings, request.NumberOfRatings.Value));

        if (request.ExternalUrl is not null)
            updates.Add(Builders<Product>.Update.Set(
                p => p.link, request.ExternalUrl));

        if (updates.Count == 0)
        {
            return new ProductUpdateResult
            {
                Status = ProductUpdateStatus.Updated,
                WasModified = false
            };
        }

        var result = await _context.Products.UpdateOneAsync(
            p => p.id == objectId,
            Builders<Product>.Update.Combine(updates));

        if (result.MatchedCount == 0)
        {
            return new ProductUpdateResult
            {
                Status = ProductUpdateStatus.NotFound,
                WasModified = false
            };
        }

        return new ProductUpdateResult
        {
            Status = ProductUpdateStatus.Updated,
            WasModified = result.ModifiedCount > 0
        };
    }

    public async Task<ProductDeleteResult> DeleteProduct(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            return new ProductDeleteResult
            {
                Status = ProductDeleteStatus.InvalidId
            };
        }

        var result = await _context.Products.DeleteOneAsync(
            p => p.id == objectId);

        if (result.DeletedCount == 0)
        {
            return new ProductDeleteResult
            {
                Status = ProductDeleteStatus.NotFound
            };
        }

        return new ProductDeleteResult
        {
            Status = ProductDeleteStatus.Deleted
        };
    }
}