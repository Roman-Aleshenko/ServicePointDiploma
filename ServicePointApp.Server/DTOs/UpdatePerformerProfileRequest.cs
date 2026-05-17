using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class UpdatePerformerProfileRequest
    {
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }

        [Url(ErrorMessage = "Некорректный URL портфолио")]
        [StringLength(300)]
        public string? PortfolioUrl { get; set; }

        [StringLength(300, ErrorMessage = "Строка сертификатов не должна превышать 300 символов")]
        public string? Certificates { get; set; }
    }
}