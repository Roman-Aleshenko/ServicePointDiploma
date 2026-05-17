using ServicePoint.DTOs;

namespace ServicePoint.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<AvailableSlotResponse>> GetAvailableSlotsAsync(int userId, AvailableSlotsRequest request);
        Task<OrderResponse> CreateOrderAsync(int userId, CreateOrderRequest request);
        Task<List<CustomerOrderResponse>> GetMyOrdersAsync(int userId);

        // Принимает userId — сам найдёт исполнителя
        Task<List<PerformerOrderResponse>> GetPerformerOrdersAsync(int userId, DateTime date);
        Task<List<PerformerOrderResponse>> GetPerformerOrdersForMonthAsync(int userId, int year, int month);

        Task<List<PerformerOrderResponse>> GetCompletedOrdersAsync(int userId);

        Task<bool> CancelOrderAsync(int orderId, int userId);

        // Принимает userId — сам найдёт исполнителя
        Task<bool> PerformerCancelOrderAsync(int orderId, int userId, string reason);

        Task<bool> RescheduleOrderAsync(int orderId, int userId, RescheduleOrderRequest request);
        Task<bool> RequestCompletionByPerformerAsync(int orderId, int userId);
        Task<bool> CompleteOrderByCustomerAsync(int orderId, int customerId);
        Task<bool> RejectCompletionByCustomerAsync(int orderId, int customerId);

        Task<List<CustomerOrderResponse>> GetCustomerHistoryAsync(int userId);
        Task<List<PerformerOrderResponse>> GetPerformerHistoryAsync(int userId);
    }
}