using System;

namespace backend.models;

public enum LoadStatus { OPEN, IN_NEGOTIATION, ASSIGNED, COMPLETED, CANCELLED }

public class Load
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    
    public string RequiredTruckType { get; set; } = string.Empty; 
    public string PickupCity { get; set; } = string.Empty;
    public string PickupCountry { get; set; } = string.Empty;
    public string DeliveryCity { get; set; } = string.Empty;
    public string DeliveryCountry { get; set; } = string.Empty;
    public float Weight { get; set; } 
    public float Volume { get; set; } 
    public float Price { get; set; }
    public string Currency { get; set; } = "EUR";
    public LoadStatus Status { get; set; } = LoadStatus.OPEN;
    public DateTime PickupDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    
    public Guid CreatedById { get; set; }
    public User? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}