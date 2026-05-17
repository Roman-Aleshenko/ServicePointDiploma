using Microsoft.EntityFrameworkCore;
using ServicePoint.Data;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
namespace ServicePoint.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;
        public ChatService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ChatMessageResponse> SaveMessageAsync(int orderId, int senderId, int
       receiverId, string text)
        {
            var message = new ChatMessage
            {
                OrderId = orderId,
                SenderId = senderId,
                ReceiverId = receiverId,
                Text = text,
                SentAt = DateTime.UtcNow
            };
            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();
            // Загружаем имя отправителя
            var sender = await _context.UserAccounts.FindAsync(senderId);
            return new ChatMessageResponse
            {
                Id = message.Id,
                OrderId = message.OrderId,
                SenderId = message.SenderId,
                SenderName = sender?.Name ?? "",
                ReceiverId = message.ReceiverId,
                Text = message.Text,
                SentAt = message.SentAt,
                IsRead = false
            };
        }
        public async Task<List<ChatMessageResponse>> GetMessagesAsync(int orderId, int userId)
        {
            return await _context.ChatMessages
            .Where(m => m.OrderId == orderId)
            .OrderBy(m => m.SentAt)
            .Select(m => new ChatMessageResponse
            {
                Id = m.Id,
                OrderId = m.OrderId,
                SenderId = m.SenderId,
                SenderName = m.Sender.Name,
                ReceiverId = m.ReceiverId,
                Text = m.Text,
                SentAt = m.SentAt,
                IsRead = m.IsRead
            })
            .ToListAsync();
        }

        public async Task<List<ChatMessageResponse>> GetAllMessagesAsync(int userId)
        {
            return await _context.ChatMessages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderByDescending(m => m.SentAt)
                .Select(m => new ChatMessageResponse
                {
                    Id = m.Id,
                    OrderId = m.OrderId,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.Name,
                    ReceiverId = m.ReceiverId,
                    Text = m.Text,
                    SentAt = m.SentAt,
                    IsRead = m.IsRead
                })
                .ToListAsync();
        }
    }
}
