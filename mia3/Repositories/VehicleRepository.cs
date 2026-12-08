using MongoDB.Driver;
using mia3.Data;
using mia3.Models;

namespace mia3.Repositories;

public interface IVehicleRepository
{
    Task<List<Vehicle>> GetAllAsync();
    Task<Vehicle?> GetByIdAsync(string id);
    Task<Vehicle> CreateAsync(Vehicle vehicle);
    Task<bool> UpdateAsync(string id, Vehicle vehicle);
    Task<bool> DeleteAsync(string id);
}

public class VehicleRepository : IVehicleRepository
{
    private readonly IMongoCollection<VehicleDocument> _collection =
        MongoDbClient.Instance.GetCollection<VehicleDocument>("vehicles");

    public async Task<List<Vehicle>> GetAllAsync()
    {
        var docs = await _collection.Find(_ => true).ToListAsync();
        return docs.Select(ToModel).ToList();
    }

    public async Task<Vehicle?> GetByIdAsync(string id)
    {
        var doc = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return doc is null ? null : ToModel(doc);
    }

    public async Task<Vehicle> CreateAsync(Vehicle vehicle)
    {
        var doc = new VehicleDocument
        {
            VinCode = vehicle.VinCode,
            LicensePlate = vehicle.LicensePlate,
            Mileage = vehicle.Mileage,
            SuccessfulRepairsCount = vehicle.SuccessfulRepairsCount
        };

        await _collection.InsertOneAsync(doc);
        return ToModel(doc);
    }

    public async Task<bool> UpdateAsync(string id, Vehicle vehicle)
    {
        var doc = new VehicleDocument
        {
            Id = id,
            VinCode = vehicle.VinCode,
            LicensePlate = vehicle.LicensePlate,
            Mileage = vehicle.Mileage,
            SuccessfulRepairsCount = vehicle.SuccessfulRepairsCount
        };

        var result = await _collection.ReplaceOneAsync(x => x.Id == id, doc);
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    private static Vehicle ToModel(VehicleDocument doc) => new()
    {
        Id = doc.Id,
        VinCode = doc.VinCode,
        LicensePlate = doc.LicensePlate,
        Mileage = doc.Mileage,
        SuccessfulRepairsCount = doc.SuccessfulRepairsCount
    };
}