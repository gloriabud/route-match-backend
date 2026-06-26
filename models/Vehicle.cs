using System;

namespace backend.models;

public enum VehicleStatus { AVAILABLE, BUSY, OFFLINE }

public class Vehicle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string LicensePlate { get; set; } = string.Empty; 
    public string Type { get; set; } = string.Empty; 
    public float CapacityWeight { get; set; } 
    public float CapacityVolume { get; set; } 
    public VehicleStatus AvailabilityStatus { get; set; } = VehicleStatus.AVAILABLE;
    
    public Guid OwnerId { get; set; }
    public User? Owner { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}