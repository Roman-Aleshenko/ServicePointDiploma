using ServicePoint.DTOs;

namespace ServicePoint.Services.Interfaces
{
    public interface IBusinessService
    {
        Task<BusinessResponse> CreateBusinessAsync(int userId, CreateBusinessRequest request);
        Task<bool> AddPerformerAsync(int userId, int businessId, AddPerformerToBusinessRequest request);
        Task<bool> RemovePerformerAsync(int userId, int businessId, int performerId);
        Task<List<PerformerShortDto>> GetPerformersAsync(int businessId);
        Task<ServiceResponse> CreateBusinessServiceAsync(int userId, CreateBusinessServiceRequest request);
        Task<ServiceResponse> UpdateBusinessServiceAsync(int userId, int serviceId, CreateBusinessServiceRequest request);
        Task<bool> DeleteBusinessServiceAsync(int userId, int serviceId);


        Task<List<ServiceResponse>> GetBusinessServicesAsync(int businessId);
        Task<PerformerShortDto?> FindPerformerByIdAsync(int performerId);
        Task<List<WorkScheduleResponse>> GetPerformerScheduleAsync(int userId, int businessId, int performerId);
        Task<WorkScheduleResponse> CreateOrUpdatePerformerScheduleAsync(int userId, int businessId, int performerId, WorkScheduleRequest request);
        Task<bool> DeletePerformerScheduleAsync(int userId, int businessId, int performerId, int scheduleId);

        Task<InvitationResponse> InvitePerformerByEmailAsync(int userId, int businessId, InvitePerformerRequest request);
        Task<bool> AcceptInvitationAsync(string token, int userId);

        Task<BusinessResponse?> GetMyBusinessAsync(int userId);

        Task<BusinessResponse?> GetBusinessByPerformerIdAsync(int performerId);
        Task<BusinessResponse> UpdateBusinessAsync(int userId, UpdateBusinessRequest request);
        Task<List<BusinessResponse>> GetAllPublicAsync();
        Task<BusinessResponse?> GetByIdAsync(int businessId);

    }
}