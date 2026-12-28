using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace backend.Models.Inventory;

public class Inventory
{
    [BsonId]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonRequired]
    public ObjectId ProductId { get; set; }

    public int OnHandQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public int ReorderLevel { get; set; } = 5;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [BsonIgnore]
    public int AvailableQuantity =>
        OnHandQuantity - ReservedQuantity;
}