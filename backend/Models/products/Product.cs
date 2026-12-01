using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models.Products;

[BsonIgnoreExtraElements]
public class Product
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("main_category")]
    public string MainCategory { get; set; } = string.Empty;

    [BsonElement("sub_category")]
    public string SubCategory { get; set; } = string.Empty;

    [BsonElement("category")]
    public string Category { get; set; } = string.Empty;

    [BsonElement("image")]
    public string Image { get; set; } = string.Empty;

    [BsonElement("images")]
    public List<string> Images { get; set; } = new();

    [BsonElement("discount_price")]
    public decimal DiscountPrice { get; set; }

    [BsonElement("actual_price")]
    public decimal ActualPrice { get; set; }

    [BsonElement("ratings")]
    public double? Ratings { get; set; }

    [BsonElement("no_of_ratings")]
    public int? NumberOfRatings { get; set; }

    [BsonElement("link")]
    public string Link { get; set; } = string.Empty;
}