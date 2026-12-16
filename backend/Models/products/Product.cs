using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace backend.Models.Products;

[BsonIgnoreExtraElements]
public class Product
{
    [BsonId]
    public ObjectId Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string MainCategory { get; set; } = string.Empty;
    public string SubCategory { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;

    public List<string> Images { get; set; } = new();
    public decimal? DiscountPrice { get; set; }
    public decimal? ActualPrice { get; set; }
    public double? Ratings { get; set; }

    public int? NumberOfRatings { get; set; }
    public string Link { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public ProductStatus Status { get; set; } = ProductStatus.Active;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
}