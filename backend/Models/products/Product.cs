using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace backend.Models.Products;

[BsonIgnoreExtraElements]
public class Product
{
    [BsonId]
    public ObjectId id { get; set; }
    public string name { get; set; } = string.Empty;
    public string main_category { get; set; } = string.Empty;
    public string sub_category { get; set; } = string.Empty;
    public string image { get; set; } = string.Empty;

    public List<string> images { get; set; } = new();
    public decimal? discount_price { get; set; }
    public decimal? actual_price { get; set; }
    public double? ratings { get; set; }

    public int? no_of_ratings { get; set; }
    public string link { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public ProductStatus status { get; set; } = ProductStatus.Active;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
}