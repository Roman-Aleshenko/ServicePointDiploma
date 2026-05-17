using Microsoft.EntityFrameworkCore;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;

namespace ServicePoint.Services
{
    public class WorkScheduleService : IWorkScheduleService
    {
        private readonly ApplicationDbContext _context;

        public WorkScheduleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkScheduleResponse>> GetSchedulesAsync(int performerId)
        {
            return await _context.WorkSchedules
                .Where(ws => ws.PerformerId == performerId)
                .Select(ws => new WorkScheduleResponse
                {
                    Id = ws.Id,
                    DayOfWeek = ws.DayOfWeek,
                    StartTime = ws.StartTime,
                    EndTime = ws.EndTime,
                    IsRemoteWork = ws.IsRemoteWork
                })
                .ToListAsync();
        }

        public async Task<WorkScheduleResponse?> GetByIdAsync(int scheduleId, int performerId)
        {
            var schedule = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.Id == scheduleId && ws.PerformerId == performerId);

            if (schedule == null)
                return null; // не найдено или не принадлежит мастеру

            return new WorkScheduleResponse
            {
                Id = schedule.Id,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                IsRemoteWork = schedule.IsRemoteWork
            };
        }

        public async Task<WorkScheduleResponse> CreateOrUpdateAsync(int performerId, WorkScheduleRequest request)
        {
            if (request.StartTime >= request.EndTime)
                throw new Exception("Время начала должно быть меньше времени окончания");

            var existing = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.PerformerId == performerId
                                        && ws.DayOfWeek == request.DayOfWeek);

            if (existing != null)
            {
                existing.StartTime = request.StartTime;
                existing.EndTime = request.EndTime;
                existing.IsRemoteWork = request.IsRemoteWork;
            }
            else
            {
                existing = new WorkSchedule
                {
                    PerformerId = performerId,
                    DayOfWeek = request.DayOfWeek,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    IsRemoteWork = request.IsRemoteWork
                };
                _context.WorkSchedules.Add(existing);
            }

            await _context.SaveChangesAsync();

            return new WorkScheduleResponse
            {
                Id = existing.Id,
                DayOfWeek = existing.DayOfWeek,
                StartTime = existing.StartTime,
                EndTime = existing.EndTime,
                IsRemoteWork = existing.IsRemoteWork
            };
        }

        public async Task<bool> DeleteAsync(int scheduleId, int performerId)
        {
            var schedule = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.Id == scheduleId && ws.PerformerId == performerId);

            if (schedule == null) return false;

            _context.WorkSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}