using ServicePoint.DTOs;
namespace ServicePoint.Services.Interfaces
{
    public interface IChatService
    {
        Task<ChatMessageResponse> SaveMessageAsync(int orderId, int senderId, int receiverId, string text);
        Task<List<ChatMessageResponse>> GetMessagesAsync(int orderId, int userId);
        Task<List<ChatMessageResponse>> GetAllMessagesAsync(int userId);
    }
}