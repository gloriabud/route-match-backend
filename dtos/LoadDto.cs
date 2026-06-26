using System;

namespace backend.dtos;

public class CreateLoadDto
{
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
    public DateTime PickupDate { get; set; }
    public DateTime DeliveryDate { get; set; }
}

public class UpdateLoadDto
{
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
    public DateTime PickupDate { get; set; }
    public DateTime DeliveryDate { get; set; }
}

public class UpdateLoadStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class LoadResponseDto
{
    public Guid Id { get; set; }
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
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PickupDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ShipperEmail { get; set; } = string.Empty;
    public Guid ShipperId { get; set; }
}