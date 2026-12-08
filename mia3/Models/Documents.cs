using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace mia3.Models;

public class VehicleDocument
{
    [BsonElement("status")]
    public string Status { get; set; } = "InService";
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("vin_code")]
    public string VinCode { get; set; } = string.Empty;

    [BsonElement("license_plate")]
    public string LicensePlate { get; set; } = string.Empty;

    [BsonElement("mileage")]
    public int Mileage { get; set; }

    [BsonElement("successful_repairs_count")]
    public int SuccessfulRepairsCount { get; set; }
}

public class MechanicDocument
{
    [BsonElement("is_schedule_reserved")]
    public bool IsScheduleReserved { get; set; }
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("specialization")]
    public Specialization Specialization { get; set; }

    [BsonElement("hourly_rate")]
    public decimal HourlyRate { get; set; }

    [BsonElement("is_active")]
    public bool IsActive { get; set; }
}

public class RepairOrderDocument
{
    [BsonElement("recorded_mileage")]
    public int RecordedMileage { get; set; }
    [BsonElement("is_client_approved")]
    public bool IsClientApproved { get; set; }
    [BsonElement("advance_payment")]
    public decimal AdvancePayment { get; set; }
    [BsonElement("final_paid_amount")]
    public decimal FinalPaidAmount { get; set; }
    [BsonElement("quality_control_passed")]
    public bool QualityControlPassed { get; set; }
    [BsonElement("reserved_parts")]
    public List<string> ReservedParts { get; set; } = new();
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("vehicle_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string VehicleId { get; set; } = string.Empty;

    [BsonElement("mechanic_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? MechanicId { get; set; }

    [BsonElement("status")]
    public OrderStatus Status { get; set; }

    [BsonElement("client_complaints")]
    public string ClientComplaints { get; set; } = string.Empty;

    [BsonElement("estimated_hours")]
    public int EstimatedHours { get; set; }

    [BsonElement("parts_cost")]
    public decimal PartsCost { get; set; }

    [BsonElement("total_cost")]
    public decimal TotalCost { get; set; }

    [BsonElement("warranty_end_date")]
    public DateTime? WarrantyEndDate { get; set; }

    [BsonElement("warranty_end_mileage")]
    public int? WarrantyEndMileage { get; set; }
}