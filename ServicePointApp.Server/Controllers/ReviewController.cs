using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost("CreateReview")]
        public async Task<IActionResult> CreateReview([FromBody] ReviewRequest request)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var success = await _reviewService.CreateReviewAsync(request, currentUserId);

                if (success)
                    return Ok(new { message = "Отзыв успешно оставлен" });

                return BadRequest("Не удалось оставить отзыв");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Внутренняя ошибка сервера" });
            }
        }

        [HttpGet("service/{serviceId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewsByService(int serviceId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByServiceIdAsync(serviceId);
                return Ok(reviews);
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Ошибка при получении отзывов" });
            }
        }

        [HttpGet("performer/{performerId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReviewsByPerformer(int performerId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByPerformerIdAsync(performerId);
                if (reviews == null || !reviews.Any())
                    return NotFound(new { message = "Отзывы не найдены" });

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при получении отзывов" });
            }
        }

        [HttpGet("performer/{performerId}/rating")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPerformerRating(int performerId)
        {
            try
            {
                var rating = await _reviewService.GetPerformerRatingAsync(performerId);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при получении рейтинга" });
            }
        }


        [HttpGet("MyReviews")]
        public async Task<IActionResult> GetMyReviews()
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var reviews = await _reviewService.GetReviewsByUserIdAsync(currentUserId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при получении отзывов" });
            }
        }

        [HttpPut("UpdateReview")]
        [Authorize]
        public async Task<IActionResult> UpdateReview([FromBody] UpdateReviewRequest request)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var response = await _reviewService.UpdateReviewAsync(request, currentUserId);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при редактировании отзыва" });
            }
        }

        [HttpPost("reply")]
        [Authorize]
        public async Task<IActionResult> AddReplyToReview([FromBody] ReplyToReviewRequest request)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var response = await _reviewService.AddReplyToReviewAsync(request, currentUserId);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при добавлении ответа" });
            }
        }


        [HttpGet("ReceivedReviews")]
        [Authorize]
        public async Task<IActionResult> GetReceivedReviews()
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var reviews = await _reviewService.GetReceivedReviewsByCurrentPerformerAsync(currentUserId);
                return Ok(reviews);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при получении отзывов" });
            }
        }

        [HttpGet("FilterReviews")]
        [Authorize]
        public async Task<IActionResult> GetFilteredReviews([FromQuery] ReviewFilterRequest filter)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var result = await _reviewService.GetFilteredReviewsAsync(filter, currentUserId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при получении отзывов" });
            }
        }



        [HttpDelete("{reviewId}")]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var success = await _reviewService.DeleteReviewAsync(reviewId, currentUserId);

                if (!success)
                    return BadRequest(new { error = "Нельзя удалить чужой отзыв или отзыв не найден" });

                return Ok(new { message = "Отзыв успешно удалён" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ошибка при удалении отзыва" });
            }
        }

    }
}

