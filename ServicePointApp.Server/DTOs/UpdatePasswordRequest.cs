using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class UpdatePasswordRequest
    {
        [Required(ErrorMessage = "Старый пароль обязателен")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Новый пароль обязателен")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Новый пароль должен содержать минимум 8 символов")]
        public string NewPassword { get; set; }
    }
}