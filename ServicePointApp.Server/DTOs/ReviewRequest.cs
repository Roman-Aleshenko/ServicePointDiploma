using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class ReviewRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификатор мастера должен быть положительным числом")]
        public int ToPerformerId { get; set; }

        [Range(1, 5, ErrorMessage = "Рейтинг должен быть от 1 до 5")]
        public int Rating { get; set; }

        [StringLength(2000, ErrorMessage = "Комментарий не должен превышать 2000 символов")]
        public string? Comment { get; set; }

        public int? ServiceId { get; set; }
    }
}