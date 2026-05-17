using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class ReplyToReviewRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификатор отзыва должен быть положительным числом")]
        public int ReviewId { get; set; }

        [Required(ErrorMessage = "Текст ответа обязателен")]
        [StringLength(2000, MinimumLength = 1, ErrorMessage = "Текст ответа должен содержать от 1 до 2000 символов")]
        public string ReplyText { get; set; }
    }
}