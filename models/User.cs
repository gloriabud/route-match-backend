using backend.models;

namespace backend.models;

public enum UserRole { Transporter, Shipper, Broker, Admin }
public enum UserStatus { Active, Suspended }

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Load> Loads { get; set; } = new List<Load>();
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}