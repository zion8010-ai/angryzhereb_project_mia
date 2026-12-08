using mia3.Models;

namespace mia3.DTOs;

// DTO для створення авто та майстра (без службових полів Id, Status тощо)
public class CreateVehicleDto
{
    public string VinCode { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public int SuccessfulRepairsCount { get; set; }
}

public class CreateMechanicDto
{
    public string Name { get; set; } = string.Empty;
    public Specialization Specialization { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;
}

// DTO для чистої відповіді по наряду-замовленню
public class RepairOrderResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string VehicleId { get; set; } = string.Empty;
    public string? MechanicId { get; set; }
    public string ClientComplaints { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal FinalPaidAmount { get; set; }
    public List<string> ReservedParts { get; set; } = new();
    public DateTime? WarrantyEndDate { get; set; }
    public int? WarrantyEndMileage { get; set; }
}
public class RegisterDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // для тесту дозволяємо вказати "User" або "Admin"
}

public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class TokenResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}

public class RefreshTokenRequestDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}