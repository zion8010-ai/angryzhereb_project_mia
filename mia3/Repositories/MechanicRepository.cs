using MongoDB.Driver;
using mia3.Data;
using mia3.Models;

namespace mia3.Repositories;

public interface IMechanicRepository
{
    Task<bool> UpdateAsync(string id, Mechanic mechanic);
    Task<List<Mechanic>> GetAllAsync();
    Task<Mechanic?> GetByIdAsync(string id);
    Task<Mechanic?> FindAvailableAsync(Specialization spec);
    Task<Mechanic> CreateAsync(Mechanic mechanic);
    Task<bool> DeleteAsync(string id);
}

public class MechanicRepository : IMechanicRepository
{
    public async Task<bool> UpdateAsync(string id, Mechanic mechanic)
    {
        var doc = new MechanicDocument
        {
            Id = id,
            Name = mechanic.Name,
            Specialization = mechanic.Specialization,
            HourlyRate = mechanic.HourlyRate,
            IsActive = mechanic.IsActive,
            IsScheduleReserved = mechanic.IsScheduleReserved
        };
        var result = await _collection.ReplaceOneAsync(x => x.Id == id, doc);
        return result.MatchedCount > 0;
    }
    private readonly IMongoCollection<MechanicDocument> _collection =
        MongoDbClient.Instance.GetCollection<MechanicDocument>("mechanics");

    public async Task<List<Mechanic>> GetAllAsync()
    {
        var docs = await _collection.Find(_ => true).ToListAsync();
        return docs.Select(ToModel).ToList();
    }

    public async Task<Mechanic?> GetByIdAsync(string id)
    {
        var doc = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return doc is null ? null : ToModel(doc);
    }

    public async Task<Mechanic?> FindAvailableAsync(Specialization spec)
    {
        var doc = await _collection
            .Find(m => m.IsActive && m.Specialization == spec)
            .FirstOrDefaultAsync();

        return doc is null ? null : ToModel(doc);
    }

    public async Task<Mechanic> CreateAsync(Mechanic mechanic)
    {
        var doc = new MechanicDocument
        {
            Name = mechanic.Name,
            Specialization = mechanic.Specialization,
            HourlyRate = mechanic.HourlyRate,
            IsActive = mechanic.IsActive
        };

        await _collection.InsertOneAsync(doc);
        return ToModel(doc);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    private static Mechanic ToModel(MechanicDocument doc) => new()
    {
        Id = doc.Id,
        Name = doc.Name,
        Specialization = doc.Specialization,
        HourlyRate = doc.HourlyRate,
        IsActive = doc.IsActive
    };
}