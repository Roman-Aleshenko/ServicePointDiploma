using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class SendMessageRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификатор заказа должен быть положительным числом")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Текст сообщения обязателен")]
        [StringLength(2000, ErrorMessage = "Текст сообщения не должен превышать 2000 символов")]
        public string Text { get; set; }
    }
}