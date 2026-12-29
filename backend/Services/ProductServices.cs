using System.Globalization;
using System.Text.RegularExpressions;
using backend.data;
using backend.DTOs.Common;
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
            Id = product.Id.ToString(),
            Title = product.Name,
            MainCategory = product.MainCategory,
            SubCategory = product.SubCategory,
            Thumbnail = product.Image,
            Images = product.Images,
            Price = product.DiscountPrice ?? 0m,
            OriginalPrice = product.ActualPrice ?? 0m,
            Rating = product.Ratings,
            NumberOfRatings = product.NumberOfRatings,
            ExternalUrl = product.Link
        };
    }
    public async Task<ApiResponse<PaginationResponse>> GetProducts(
        ProductPaginationRequest request)
    {
        var response = new ApiResponse<PaginationResponse>();

        try
        {
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var filter = Builders<Product>.Filter.Ne(
                p => p.IsDeleted, true
            );

            if (request.MainCategories?.Count > 0)
                filter &= Builders<Product>.Filter.In(
                    p => p.MainCategory, request.MainCategories);

            if (request.Categories?.Count > 0)
                filter &= Builders<Product>.Filter.In(
                    p => p.SubCategory, request.Categories);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = new BsonRegularExpression(
                    Regex.Escape(request.Search.Trim()), "i");

                filter &= Builders<Product>.Filter.Or(
                    Builders<Product>.Filter.Regex(p => p.Name, search),
                    Builders<Product>.Filter.Regex(p => p.MainCategory, search),
                    Builders<Product>.Filter.Regex(p => p.SubCategory, search)
                );
            }

            if (request.MinPrice.HasValue)
                filter &= Builders<Product>.Filter.Gte(
                    p => p.DiscountPrice, request.MinPrice.Value);

            if (request.MaxPrice.HasValue)
                filter &= Builders<Product>.Filter.Lte(
                    p => p.DiscountPrice, request.MaxPrice.Value);

            if (request.MinRating.HasValue)
                filter &= Builders<Product>.Filter.Gte(
                    p => p.Ratings, request.MinRating.Value);

            var sortOrder = request.SortOrder?.ToLowerInvariant();

            var sort = request.SortBy?.ToLowerInvariant() switch
            {
                "price" => sortOrder == "desc"
                    ? Builders<Product>.Sort.Descending(p => p.DiscountPrice)
                    : Builders<Product>.Sort.Ascending(p => p.DiscountPrice),

                "rating" => sortOrder == "asc"
                    ? Builders<Product>.Sort.Ascending(p => p.Ratings)
                    : Builders<Product>.Sort.Descending(p => p.Ratings),

                "title" => sortOrder == "desc"
                    ? Builders<Product>.Sort.Descending(p => p.Name)
                    : Builders<Product>.Sort.Ascending(p => p.Name),

                _ => sortOrder == "desc"
                    ? Builders<Product>.Sort.Descending(p => p.Id)
                    : Builders<Product>.Sort.Ascending(p => p.Id)
            };

            var totalProducts = await _context.Products.CountDocumentsAsync(filter);

            var skip = (int)Math.Min(
                (long)(page - 1) * pageSize,
                int.MaxValue);

            var products = await _context.Products
                .Find(filter)
                .Sort(sort)
                .Skip(skip)
                .Limit(pageSize)
                .ToListAsync();

            var result = new PaginationResponse
            {
                Products = [.. products.Select(MapToResponse)],
                Page = page,
                PageSize = pageSize,
                TotalProducts = totalProducts,
                TotalPages = (int)Math.Ceiling(
                    (double)totalProducts / pageSize)
            };

            response = ApiResponse<PaginationResponse>.SuccessResponse(
                result,
                "Products retrieved successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve products");
        }
    }
    public async Task<ApiResponse<ProductResponse>> GetProductById(string id)
    {
        var response = new ApiResponse<ProductResponse>();
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return response.ErrorResponse("Please provide valid product id");
            var product = await _context.Products
                .Find(p => p.Id == objectId && p.IsDeleted != true)
                .FirstOrDefaultAsync();

            if (product == null)
                return response.ErrorResponse("Product not found");

            response = ApiResponse<ProductResponse>.SuccessResponse(MapToResponse(product), "Product retrieved successfully");
            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("An unexpected error occurred");
        }
    }
    public async Task<ApiResponse<List<CategoryResponce>>> GetCategories()
    {
        var response = new ApiResponse<List<CategoryResponce>>();

        try
        {
            var categories = await _context.Products
                .Find(p => p.IsDeleted != true)
                .Project(p => new
                {
                    p.MainCategory,
                    p.SubCategory
                })
                .ToListAsync();

            var result = categories
                .Where(p =>
                    !string.IsNullOrWhiteSpace(p.MainCategory) &&
                    !string.IsNullOrWhiteSpace(p.SubCategory))
                .GroupBy(p => p.MainCategory)
                .Select(group => new CategoryResponce
                {
                    MainCategory = group.Key,
                    SubCategory = [.. group
                    .Select(x => x.SubCategory)
                    .Distinct()
                    .OrderBy(x => x)]
                })
                .OrderBy(x => x.MainCategory)
                .ToList();

            response = ApiResponse<List<CategoryResponce>>.SuccessResponse(
                result,
                "Categories retrieved successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to retrieve categories");
        }
    }
    public async Task<ApiResponse<ProductResponse>> SaveProduct(
    SaveProductRequest request)
    {
        var response = new ApiResponse<ProductResponse>();

        try
        {
            var product = new Product
            {
                Name = request.Title,
                MainCategory = request.MainCategory,
                SubCategory = request.SubCategory,
                Image = request.Thumbnail,
                Images = request.Images,
                DiscountPrice = request.Price,
                ActualPrice = request.OriginalPrice,
                Ratings = request.Rating,
                NumberOfRatings = request.NumberOfRatings,
                Link = request.ExternalUrl
            };

            if (string.IsNullOrWhiteSpace(request.Id))
            {
                await _context.Products.InsertOneAsync(product);
            }
            else
            {
                if (!ObjectId.TryParse(request.Id, out var objectId))
                    return response.ErrorResponse("Invalid product ID");

                product.Id = objectId;

                await _context.Products.ReplaceOneAsync(
                    p => p.Id == objectId,
                    product,
                    new ReplaceOptions { IsUpsert = true }
                );
            }

            response = ApiResponse<ProductResponse>.SuccessResponse(
                MapToResponse(product),
                "Product saved successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to save product");
        }
    }
    public async Task<ApiResponse<bool>> DeleteProduct(string id)
    {
        var response = new ApiResponse<bool>();
        try
        {
            if (!ObjectId.TryParse(id, out _))
                return response.ErrorResponse("Please provide valid product id");

            var filter = Builders<Product>.Filter.And(
            Builders<Product>.Filter.Eq(p => p.Id, ObjectId.Parse(id)),
            Builders<Product>.Filter.Ne(p => p.IsDeleted, true));

            var Update = Builders<Product>.Update.Set(p => p.IsDeleted, true).Set(p => p.DeletedAt, DateTime.UtcNow);
            var result = await _context.Products.UpdateOneAsync(filter, Update);
            if (result.MatchedCount == 0)
                return response.ErrorResponse("Product not found");

            response = ApiResponse<bool>.SuccessResponse(
                true,
                "Product deleted successfully"
            );

            return response;
        }
        catch (Exception)
        {
            return response.ErrorResponse("Failed to delete product");
        }

    }
}