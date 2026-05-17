using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    [ApiController]
    [Route("api/services")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _service;

        public ServiceController(IServiceService service)
        {
            _service = service;
        }
 
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        
        [HttpGet("PerformerServices/{performerId}")]
        public async Task<IActionResult> GetByPerformer(int performerId)
        {
            return Ok(await _service.GetServicesByPerformerAsync(performerId));
        }

     
        [HttpPost("Search")]
        public async Task<IActionResult> Search(ServiceSearchRequest request)
        {
            return Ok(await _service.SearchAsync(request));
        }


        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("GetServicesByCategoryId")]
        public async Task<IActionResult> GetServicesByCategoryId(int id)
        {
            return Ok(await _service.GetServicesByCategoryIdAsync(id));
        }

        [HttpGet("autocomplete")]
        [AllowAnonymous]
        public async Task<IActionResult> Autocomplete([FromQuery] string q, [FromQuery] string? city)
        {
            if (string.IsNullOrWhiteSpace(q)) return Ok(new List<object>());
            var results = await _service.GetSuggestionsAsync(q, city);
            return Ok(results);
        }

        [HttpGet("cities")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCities()
        {
            var cities = await _service.GetCitiesAsync();
            return Ok(cities);
        }
    }
}