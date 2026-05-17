using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    [ApiController]
    [Route("api/favorites")]
    [Authorize]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var favorites = await _favoriteService.GetFavoritesAsync(userId);
            return Ok(favorites);
        }

        [HttpPost("{serviceId}")]
        public async Task<IActionResult> Add(int serviceId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _favoriteService.AddToFavoritesAsync(userId, serviceId);
            return result ? Ok() : BadRequest("Не удалось добавить в избранное");
        }

        [HttpDelete("{serviceId}")]
        public async Task<IActionResult> Remove(int serviceId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _favoriteService.RemoveFromFavoritesAsync(userId, serviceId);
            return result ? Ok() : NotFound();
        }
    }
}