using System;

namespace backend.models;

public class CompanyRating
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }
    public Guid GivenByUserId { get; set; }
    public User? GivenByUser { get; set; }
    public float Score { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}