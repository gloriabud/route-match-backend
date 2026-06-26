using System;

namespace backend.models;

public class Message
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid LoadId { get; set; }
    public Load? Load { get; set; }

    public Guid SenderId { get; set; }
    public User? Sender { get; set; }

    public Guid ReceiverId { get; set; }
    public User? Receiver { get; set; }

    public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}