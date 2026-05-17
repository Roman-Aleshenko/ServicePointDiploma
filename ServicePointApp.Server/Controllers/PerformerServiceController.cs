using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    [ApiController]
    [Route("api/services")]
    public class PerformerServiceController : ControllerBase
    {
        private readonly IServiceService _service;

        public PerformerServiceController(IServiceService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateServiceRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return Ok(await _service.CreateServiceAsync(userId, request));
        }

        [Authorize]
        [HttpGet("MyServices")]
        public async Task<IActionResult> GetMy()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return Ok(await _service.GetMyServicesAsync(userId));
        }

        [Authorize]
        [HttpPut("UpdateService{id}")]
        public async Task<IActionResult> Update(int id, CreateServiceRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _service.UpdateServiceAsync(id, userId, request);

            return result == null ? NotFound() : Ok(result);
        }

        [Authorize]
        [HttpDelete("DeleteService{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var success = await _service.DeleteServiceAsync(id, userId);

            return success ? Ok() : NotFound();
        }
    }
}