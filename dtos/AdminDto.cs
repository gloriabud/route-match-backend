namespace backend.dtos;

public class UserAdminDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateUserStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class StatsDto
{
    public int TotalUsers { get; set; }
    public int TotalCompanies { get; set; }
    public int TotalLoads { get; set; }
    public int TotalVehicles { get; set; }
    public int TotalMessages { get; set; }
    public int ActiveLoads { get; set; }
    public int SuspendedUsers { get; set; }
}