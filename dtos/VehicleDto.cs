using System;

namespace backend.dtos;

public class CreateVehicleDto
{
    public string LicensePlate { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public float CapacityWeight { get; set; }
    public float CapacityVolume { get; set; }
}

public class UpdateVehicleStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class VehicleResponseDto
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public float CapacityWeight { get; set; }
    public float CapacityVolume { get; set; }
    public string Status { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}