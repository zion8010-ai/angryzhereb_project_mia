using System.ComponentModel.DataAnnotations;

namespace mia3.Models;

public enum Specialization { Engine, Chassis, Electrical }
public enum OrderStatus { Diagnostics, PendingApproval, InProgress, ReadyForPickup, Completed }


public class Vehicle
{
    public string Status { get; set; } = "InService";
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "VIN-код є обов'язковим")]
    [RegularExpression("^[A-HJ-NPR-Z0-9]{17}$", ErrorMessage = "Некоректний VIN-код")]
    public string VinCode { get; set; } = string.Empty;

    [Required]
    public string LicensePlate { get; set; } = string.Empty;

    [Range(0, 1000000, ErrorMessage = "Некоректний пробіг")]
    public int Mileage { get; set; }

    public int SuccessfulRepairsCount { get; set; }
}

public class Mechanic
{
    public bool IsScheduleReserved { get; set; }
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Specialization Specialization { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; }
}

public class RepairOrder
{
    public int RecordedMileage { get; set; }          
    public bool IsClientApproved { get; set; }      
    public decimal AdvancePayment { get; set; }       
    public decimal FinalPaidAmount { get; set; }      
    public bool QualityControlPassed { get; set; }    
    public List<string> ReservedParts { get; set; } = new(); 
    public string Id { get; set; } = string.Empty;
    public string VehicleId { get; set; } = string.Empty;
    public string? MechanicId { get; set; }
    public OrderStatus Status { get; set; }
    public string ClientComplaints { get; set; } = string.Empty;

    public int EstimatedHours { get; set; }
    public decimal PartsCost { get; set; }
    public decimal TotalCost { get; set; }

    public DateTime? WarrantyEndDate { get; set; }
    public int? WarrantyEndMileage { get; set; }
}