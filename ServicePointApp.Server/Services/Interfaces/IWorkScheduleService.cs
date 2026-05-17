using ServicePoint.DTOs;

namespace ServicePoint.Services.Interfaces
{
    public interface IWorkScheduleService
    {
        Task<List<WorkScheduleResponse>> GetSchedulesAsync(int performerId);
        Task<WorkScheduleResponse> CreateOrUpdateAsync(int performerId, WorkScheduleRequest request);
        Task<WorkScheduleResponse?> GetByIdAsync(int scheduleId, int performerId);
        Task<bool> DeleteAsync(int scheduleId, int performerId);
    }
}