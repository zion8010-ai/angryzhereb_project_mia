using MongoDB.Driver;
using mia3.Data;
using mia3.Models;

namespace mia3.Repositories;

public interface IRepairOrderRepository
{
    Task<List<RepairOrder>> GetAllAsync();
    Task<RepairOrder?> GetByIdAsync(string id);
    Task<RepairOrder> CreateAsync(RepairOrder order);
    Task<bool> UpdateAsync(string id, RepairOrder order);
    Task<bool> DeleteAsync(string id);
}

public class RepairOrderRepository : IRepairOrderRepository
{
    private readonly IMongoCollection<RepairOrderDocument> _collection =
        MongoDbClient.Instance.GetCollection<RepairOrderDocument>("orders");

    public async Task<List<RepairOrder>> GetAllAsync()
    {
        var docs = await _collection.Find(_ => true).ToListAsync();
        return docs.Select(ToModel).ToList();
    }

    public async Task<RepairOrder?> GetByIdAsync(string id)
    {
        var doc = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return doc is null ? null : ToModel(doc);
    }

    public async Task<RepairOrder> CreateAsync(RepairOrder order)
    {
        var doc = new RepairOrderDocument
        {
            VehicleId = order.VehicleId,
            MechanicId = order.MechanicId,
            Status = order.Status,
            ClientComplaints = order.ClientComplaints,
            EstimatedHours = order.EstimatedHours,
            PartsCost = order.PartsCost,
            TotalCost = order.TotalCost,
            WarrantyEndDate = order.WarrantyEndDate,
            WarrantyEndMileage = order.WarrantyEndMileage
        };

        await _collection.InsertOneAsync(doc);
        return ToModel(doc);
    }

    public async Task<bool> UpdateAsync(string id, RepairOrder order)
    {
        var doc = new RepairOrderDocument
        {
            Id = id,
            VehicleId = order.VehicleId,
            MechanicId = order.MechanicId,
            Status = order.Status,
            ClientComplaints = order.ClientComplaints,
            EstimatedHours = order.EstimatedHours,
            PartsCost = order.PartsCost,
            TotalCost = order.TotalCost,
            WarrantyEndDate = order.WarrantyEndDate,
            WarrantyEndMileage = order.WarrantyEndMileage
        };

        var result = await _collection.ReplaceOneAsync(x => x.Id == id, doc);
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    private static RepairOrder ToModel(RepairOrderDocument doc) => new()
    {
        Id = doc.Id,
        VehicleId = doc.VehicleId,
        MechanicId = doc.MechanicId,
        Status = doc.Status,
        ClientComplaints = doc.ClientComplaints,
        EstimatedHours = doc.EstimatedHours,
        PartsCost = doc.PartsCost,
        TotalCost = doc.TotalCost,
        WarrantyEndDate = doc.WarrantyEndDate,
        WarrantyEndMileage = doc.WarrantyEndMileage
    };
}