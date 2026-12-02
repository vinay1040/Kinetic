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

    public async Task<ProductSaveResult> SaveProduct(SaveProductRequest request)
    {
        var product = new Product
        {
            name = request.Title,
            main_category = request.MainCategory,
            sub_category = request.SubCategory,
            Category = request.Category,
            image = request.Thumbnail,
            images = request.Images,
            discount_price = request.Price,
            actual_price = request.OriginalPrice,
            ratings = request.Rating,
            no_of_ratings = request.NumberOfRatings,
            link = request.ExternalUrl
        };
        if (string.IsNullOrWhiteSpace(request.Id))
        {
            await _context.Products.InsertOneAsync(product);
            return new ProductSaveResult
            {
                Product = MapToResponse(product)
            };
        }
        if (!ObjectId.TryParse(request.Id, out var objectId))
        {
            return new ProductSaveResult
            {
                Error = "Invalid product ID."
            };
        }
        product.id = objectId;
        var result = await _context.Products.ReplaceOneAsync(p => p.id == objectId, product, new ReplaceOptions { IsUpsert = false });
        if (result.MatchedCount == 0)
        {
            return new ProductSaveResult
            {
                Error = "Product not found."
            };
        }

        return new ProductSaveResult
        {
            Product = MapToResponse(product)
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
