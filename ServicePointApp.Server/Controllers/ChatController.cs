using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicePoint.Data;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    [ApiController]
    [Route("api/chat")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IChatService _chatService;

        public ChatController(ApplicationDbContext db, IChatService chatService)
        {
            _db = db;
            _chatService = chatService;
        }

        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var messages = await _db.ChatMessages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            var seen = new HashSet<string>();
            var conversations = new List<ConversationResponse>();

            foreach (var m in messages)
            {
                int otherUserId = m.SenderId == userId ? m.ReceiverId : m.SenderId;
                int u1 = Math.Min(userId, otherUserId);
                int u2 = Math.Max(userId, otherUserId);
                string key = $"pair-{u1}-{u2}";
                string otherUserName = (m.SenderId == userId ? m.Receiver?.Name : m.Sender?.Name) ?? "Неизвестно";

                if (!seen.Contains(key))
                {
                    seen.Add(key);
                    conversations.Add(new ConversationResponse
                    {
                        Key = key,
                        OtherUserId = otherUserId,
                        OtherUserName = otherUserName,
                        LastMessage = m.Text,
                        LastMessageAt = m.SentAt
                    });
                }
            }

            return Ok(conversations);
        }

        [HttpGet("with/{otherUserId}")]
        public async Task<IActionResult> GetConversationWith(int otherUserId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var messages = await _db.ChatMessages
                .Where(m =>
                    (m.SenderId == userId && m.ReceiverId == otherUserId) ||
                    (m.SenderId == otherUserId && m.ReceiverId == userId))
                .OrderBy(m => m.SentAt)
                .Select(m => new ChatMessageResponse
                {
                    Id = m.Id,
                    OrderId = m.OrderId,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.Name,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver.Name,
                    Text = m.Text,
                    SentAt = m.SentAt,
                    IsRead = m.IsRead
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetHistory(int orderId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var messages = await _db.ChatMessages
                .Where(m => m.OrderId == orderId
                         && (m.SenderId == userId || m.ReceiverId == userId))
                .OrderBy(m => m.SentAt)
                .Select(m => new ChatMessageResponse
                {
                    Id = m.Id,
                    OrderId = m.OrderId,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.Name,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver.Name,
                    Text = m.Text,
                    SentAt = m.SentAt,
                    IsRead = m.IsRead
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpGet("system")]
        public async Task<IActionResult> GetSystemMessages()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var messages = await _chatService.GetAllMessagesAsync(userId);
            return Ok(messages);
        }
    }
}