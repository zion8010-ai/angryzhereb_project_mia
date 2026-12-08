using mia3.Models;
using MongoDB.Driver;

namespace mia3.Data;

public class MongoDbClient
{
    private static IMongoDatabase _db = null!;
    private static MongoDbClient? _instance;

    public static MongoDbClient Instance => _instance ??= new MongoDbClient();

    private MongoDbClient()
    {
        var connectionString = "mongodb+srv://zion8010_db_user:lWS7DeIy7qzxArNw@cluster0.9lck7na.mongodb.net/?retryWrites=true&w=majority";
        var client = new MongoClient(connectionString);
        _db = client.GetDatabase("auto_service_db");
    }

    public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
    public IMongoCollection<User> Users => _db.GetCollection<User>("users");
}