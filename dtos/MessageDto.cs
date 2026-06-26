using System;

namespace backend.dtos;

public class SendMessageDto
{
    public Guid LoadId { get; set; }
    public Guid ReceiverId { get; set; }
    public string Content { get; set; } = string.Empty;
}

public class MessageResponseDto
{
    public Guid Id { get; set; }
    public Guid LoadId { get; set; }
    public string LoadTitle { get; set; } = string.Empty;
    public Guid SenderId { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public Guid ReceiverId { get; set; }
    public string ReceiverEmail { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}