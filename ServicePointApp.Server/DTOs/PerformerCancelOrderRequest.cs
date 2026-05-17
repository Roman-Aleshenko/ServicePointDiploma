using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class PerformerCancelOrderRequest
    {
        [Required(ErrorMessage = "Причина отмены обязательна")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Причина должна содержать от 5 до 500 символов")]
        public string Reason { get; set; }
    }
}