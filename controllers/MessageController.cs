using backend.Data;
using backend.dtos;
using backend.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace backend.controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MessagesController(AppDbContext context) { _context = context; }

    [HttpPost]
    public async Task<IActionResult> SendMessage(SendMessageDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var message = new Message
        {
            LoadId = dto.LoadId, SenderId = userId,
            ReceiverId = dto.ReceiverId, Content = dto.Content,
            IsRead = false
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
        return Ok("Mesaj trimis cu succes!");
    }

    [HttpGet("inbox")]
    public async Task<IActionResult> GetInbox()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var messages = await _context.Messages
            .Include(m => m.Load).Include(m => m.Sender).Include(m => m.Receiver)
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        var inbox = messages
            .GroupBy(m => new { m.LoadId, OtherUserId = m.SenderId == userId ? m.ReceiverId : m.SenderId })
            .Select(g => {
                var lastMsg = g.First();
                var otherUser = lastMsg.SenderId == userId ? lastMsg.Receiver : lastMsg.Sender;
                var unreadCount = g.Count(m => m.ReceiverId == userId && !m.IsRead);
                return new {
                    LoadId = g.Key.LoadId,
                    LoadTitle = lastMsg.Load!.Title,
                    OtherUserId = g.Key.OtherUserId,
                    OtherUserEmail = otherUser!.Email,
                    LastMessage = lastMsg.Content,
                    LastMessageDate = lastMsg.CreatedAt,
                    UnreadCount = unreadCount
                };
            }).ToList();

        return Ok(inbox);
    }

    // GET api/messages/{loadId}/{otherUserId} — conversație + marchează ca citite
    [HttpGet("{loadId}/{otherUserId}")]
    public async Task<IActionResult> GetConversation(Guid loadId, Guid otherUserId)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var messages = await _context.Messages
            .Where(m => m.LoadId == loadId &&
                       ((m.SenderId == userId && m.ReceiverId == otherUserId) ||
                        (m.SenderId == otherUserId && m.ReceiverId == userId)))
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        // Marchează automat ca citite mesajele primite
        var unread = messages.Where(m => m.ReceiverId == userId && !m.IsRead).ToList();
        foreach (var msg in unread) msg.IsRead = true;
        if (unread.Any()) await _context.SaveChangesAsync();

        return Ok(messages.Select(m => new {
            m.Id, m.SenderId, m.Content, m.CreatedAt, m.IsRead
        }));
    }

    // GET api/messages/unread-count — numărul de mesaje necitite (pentru notificări)
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var count = await _context.Messages
            .CountAsync(m => m.ReceiverId == userId && !m.IsRead);

        return Ok(new { unreadCount = count });
    }
}