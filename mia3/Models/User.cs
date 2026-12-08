using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace mia3.Models;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("username")]
    public string Username { get; set; } = string.Empty;

    [BsonElement("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("role")]
    public string Role { get; set; } = "User"; // "User" або "Admin"

    [BsonElement("refresh_token")]
    public string? RefreshToken { get; set; }

    [BsonElement("refresh_token_expiry")]
    public DateTime? RefreshTokenExpiry { get; set; }
}