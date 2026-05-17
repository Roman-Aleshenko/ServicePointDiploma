using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class InvitePerformerRequest
    {
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        [StringLength(100, ErrorMessage = "Email не должен превышать 100 символов")]
        public string Email { get; set; }
    }
}