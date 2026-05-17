using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        // 1. Мой профиль (с мастерскими полями, если есть)
        [HttpGet("AboutThisProfile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var profile = await _profileService.GetProfileAsync(userId);
            if (profile == null) return NotFound();
            return Ok(profile);
        }

        // 2. Публичный профиль мастера по performerId (без авторизации)
        [AllowAnonymous]
        [HttpGet("performer/{performerId}")]
        public async Task<IActionResult> GetPublicPerformerProfile(int performerId)
        {
            var profile = await _profileService.GetPublicPerformerProfileAsync(performerId);
            if (profile == null) return NotFound();
            return Ok(profile);
        }

        // 3. Обновить общий профиль
        [HttpPatch("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var updated = await _profileService.UpdateProfileAsync(userId, request);
            if (!updated) return NotFound();
            return Ok("Профиль успешно обновлён!");
        }

        // 4. Сменить пароль
        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(UpdatePasswordRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var updated = await _profileService.UpdatePasswordAsync(userId, request);
            if (!updated) return NotFound();
            return Ok("Пароль успешно обновлён!");
        }

        // 5. Стать мастером
        [HttpPost("BecomePerformer")]
        public async Task<IActionResult> BecomePerformer(BecomePerformerRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _profileService.BecomePerformerAsync(userId, request);
            if (!result) return BadRequest("Ошибка создания мастера!");
            return Ok("Теперь вы мастер!");
        }

        // 7. Обновить бизнес-адрес
        [HttpPut("business-address")]
        public async Task<IActionResult> UpdateBusinessAddress(UpdateBusinessAddressRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _profileService.UpdateBusinessAddressAsync(userId, request);
            if (!success) return NotFound("Вы не мастер");
            return Ok("Адрес обновлён");
        }

        // 8. Сменить режим работы
        [HttpPut("change-work-mode")]
        public async Task<IActionResult> ChangeWorkMode(ChangeWorkModeRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _profileService.ChangeWorkModeAsync(userId, request);
            if (!success) return BadRequest("Не удалось изменить режим (проверьте адрес)");
            return Ok("Режим работы изменён. Будущие заказы отменены.");
        }
    }
}