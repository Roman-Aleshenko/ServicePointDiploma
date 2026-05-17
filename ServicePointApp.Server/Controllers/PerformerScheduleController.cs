using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    [ApiController]
    [Route("api/schedule")]
    [Authorize]
    public class PerformerScheduleController : ControllerBase
    {
        private readonly IWorkScheduleService _scheduleService;
        private readonly ApplicationDbContext _context; // для проверки мастера

        public PerformerScheduleController(IWorkScheduleService scheduleService, ApplicationDbContext context)
        {
            _scheduleService = scheduleService;
            _context = context;
        }

        private async Task<Performer?> GetCurrentPerformerAsync()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
        }

        [HttpGet]
        public async Task<IActionResult> GetMySchedule()
        {
            var performer = await GetCurrentPerformerAsync();
            if (performer == null) return Forbid();

            var schedules = await _scheduleService.GetSchedulesAsync(performer.Id);
            return Ok(schedules);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var performer = await GetCurrentPerformerAsync();
            if (performer == null) return Forbid();

            var schedule = await _scheduleService.GetByIdAsync(id, performer.Id);
            if (schedule == null) return NotFound("График не найден или не принадлежит вам");

            return Ok(schedule);
        }

        [HttpPut]
        public async Task<IActionResult> CreateOrUpdate(WorkScheduleRequest request)
        {
            var performer = await GetCurrentPerformerAsync();
            if (performer == null) return Forbid();

            var result = await _scheduleService.CreateOrUpdateAsync(performer.Id, request);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var performer = await GetCurrentPerformerAsync();
            if (performer == null) return Forbid();

            var success = await _scheduleService.DeleteAsync(id, performer.Id);
            if (!success) return NotFound();
            return Ok();
        }
    }
}