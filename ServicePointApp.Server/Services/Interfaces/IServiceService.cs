using ServicePoint.DTOs;

namespace ServicePoint.Services.Interfaces
{
    public interface IServiceService
    {
        // CRUD
        Task<ServiceResponse> CreateServiceAsync(int userId, CreateServiceRequest request);
        Task<ServiceResponse?> UpdateServiceAsync(int id, int userId, CreateServiceRequest request);
        Task<bool> DeleteServiceAsync(int id, int userId);

        // получение
        Task<ServiceResponse?> GetByIdAsync(int id);
        Task<List<ServiceResponse>> GetAllAsync();
        Task<List<ServiceResponse>> GetServicesByCategoryIdAsync(int categoryId);

        // 🔥 ВАЖНО — услуги мастера
        Task<List<ServiceResponse>> GetServicesByPerformerAsync(int performerId);
        Task<List<ServiceResponse>> GetMyServicesAsync(int userId);

        // 🔥 поиск
        Task<List<ServiceResponse>> SearchAsync(ServiceSearchRequest request);
        Task<List<ServiceSuggestionResponse>> GetSuggestionsAsync(string query, string? city);
        Task<List<string>> GetCitiesAsync();
    }
}