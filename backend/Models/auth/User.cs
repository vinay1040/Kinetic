using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using backend.Models.Addresses;
namespace backend.Models;
public enum UserRole
{
    Customer,
    Admin
}
public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public List<Address> Addresses { get; set; } = new();

    [BsonRepresentation(BsonType.String)]
    public UserRole Role { get; set; } = UserRole.Customer;

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime? DeletedAt { get; set; }
}