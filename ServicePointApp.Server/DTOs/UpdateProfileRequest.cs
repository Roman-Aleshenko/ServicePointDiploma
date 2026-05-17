using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class UpdateProfileRequest
    {
        [StringLength(50, ErrorMessage = "Имя не должно превышать 50 символов")]
        public string? Name { get; set; }

        [Phone(ErrorMessage = "Некорректный формат номера телефона")]
        public string? PhoneNumber { get; set; }

        [StringLength(50, ErrorMessage = "Город не должен превышать 50 символов")]
        public string? City { get; set; }

        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }

        [Url(ErrorMessage = "Некорректный URL портфолио")]
        [StringLength(300)]
        public string? PortfolioUrl { get; set; }

        [StringLength(300, ErrorMessage = "Строка сертификатов не должна превышать 300 символов")]
        public string? Certificates { get; set; }
    }
}