using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

/// <summary>
/// Контроллер управления компаниями (бизнесами).
/// Публичные эндпоинты (GET список, GET по id) помечены [AllowAnonymous].
/// Остальные — требуют JWT.
/// </summary>
[ApiController]
[Route("api/business")]
[Authorize]
public class BusinessController : ControllerBase
{
    private readonly IBusinessService _businessService;
    public BusinessController(IBusinessService businessService)
    {
        _businessService = businessService;
    }

    /// <summary>POST /api/business/create — создаёт компанию, текущий пользователь становится владельцем.</summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateBusinessRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        try
        {
            var result = await _businessService.CreateBusinessAsync(userId, request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    /// <summary>POST /api/business/{businessId}/performers — добавляет мастера в компанию. Только для владельца.</summary>
    [HttpPost("{businessId}/performers")]
    public async Task<IActionResult> AddPerformer(int businessId, AddPerformerToBusinessRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var success = await _businessService.AddPerformerAsync(userId, businessId, request);
        if (!success) return BadRequest("Не удалось добавить сотрудника");
        return Ok();
    }

    [HttpDelete("{businessId}/performers/{performerId}")]
    public async Task<IActionResult> RemovePerformer(int businessId, int performerId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var success = await _businessService.RemovePerformerAsync(userId, businessId, performerId);
        if (!success) return NotFound();
        return Ok();
    }

    [HttpGet("{businessId}/performers")]
    public async Task<IActionResult> GetPerformers(int businessId)
    {
        var performers = await _businessService.GetPerformersAsync(businessId);
        return Ok(performers);
    }

    [HttpPost("{businessId}/services")]
    public async Task<IActionResult> CreateService(int businessId, CreateBusinessServiceRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        // В сервисе проверка, что userId == business.OwnerUserId
        var result = await _businessService.CreateBusinessServiceAsync(userId, request);
        return Ok(result);
    }



    [HttpGet("my")]
    public async Task<IActionResult> GetMyBusiness()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var business = await _businessService.GetMyBusinessAsync(userId);
        if (business == null) return NotFound();
        return Ok(business);
    }





    // Получить все услуги компании
    [HttpGet("{businessId}/services")]
    public async Task<IActionResult> GetBusinessServices(int businessId)
    {
        var services = await _businessService.GetBusinessServicesAsync(businessId);
        return Ok(services);
    }

    // Поиск мастера по ID (для идентификации перед добавлением)
    [HttpGet("find-performer/{performerId}")]
    public async Task<IActionResult> FindPerformer(int performerId)
    {
        var performer = await _businessService.FindPerformerByIdAsync(performerId);
        if (performer == null) return NotFound("Мастер не найден");
        return Ok(performer);
    }

    // Получить график сотрудника компании
    [HttpGet("{businessId}/performers/{performerId}/schedule")]
    public async Task<IActionResult> GetPerformerSchedule(int businessId, int performerId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var schedule = await _businessService.GetPerformerScheduleAsync(userId, businessId, performerId);
        return Ok(schedule);
    }

    // Создать или обновить день графика сотрудника
    [HttpPut("{businessId}/performers/{performerId}/schedule")]
    public async Task<IActionResult> CreateOrUpdatePerformerSchedule(int businessId, int performerId, WorkScheduleRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        try
        {
            var result = await _businessService.CreateOrUpdatePerformerScheduleAsync(userId, businessId, performerId, request);
            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Удалить день графика сотрудника
    [HttpDelete("{businessId}/performers/{performerId}/schedule/{scheduleId}")]
    public async Task<IActionResult> DeletePerformerSchedule(int businessId, int performerId, int scheduleId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var success = await _businessService.DeletePerformerScheduleAsync(userId, businessId, performerId, scheduleId);
        if (!success) return NotFound();
        return Ok();
    }

    // Пригласить мастера по email
    [HttpPost("{businessId}/invite")]
    public async Task<IActionResult> InvitePerformer(int businessId, InvitePerformerRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        try
        {
            var result = await _businessService.InvitePerformerByEmailAsync(userId, businessId, request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Принять приглашение (переход по ссылке мастером)
    [HttpGet("accept-invitation")]
    public async Task<IActionResult> AcceptInvitation([FromQuery] string token)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        try
        {
            var success = await _businessService.AcceptInvitationAsync(token, userId);
            if (!success) return BadRequest("Приглашение недействительно или истекло");
            return Ok("Вы успешно присоединились к компании");
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [AllowAnonymous]
    [HttpGet("{businessId:int}")]
    public async Task<IActionResult> GetById(int businessId)
    {
        var business = await _businessService.GetByIdAsync(businessId);
        if (business == null) return NotFound();
        return Ok(business);
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<IActionResult> GetAllPublic()
    {
        var businesses = await _businessService.GetAllPublicAsync();
        return Ok(businesses);
    }

    [AllowAnonymous]
    [HttpGet("by-performer/{performerId}")]
    public async Task<IActionResult> GetByPerformer(int performerId)
    {
        var business = await _businessService.GetBusinessByPerformerIdAsync(performerId);
        if (business == null) return NotFound();
        return Ok(business);
    }

    [HttpDelete("services/{serviceId}")]
    public async Task<IActionResult> DeleteService(int serviceId)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var success = await _businessService.DeleteBusinessServiceAsync(userId, serviceId);
        if (!success) return NotFound();
        return Ok();
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update(UpdateBusinessRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _businessService.UpdateBusinessAsync(userId, request);
        return Ok(result);
    }
}