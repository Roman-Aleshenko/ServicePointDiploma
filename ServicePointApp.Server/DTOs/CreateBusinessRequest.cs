using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class CreateBusinessRequest
    {
        [Required(ErrorMessage = "Название компании обязательно")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 100 символов")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Широта обязательна")]
        [Range(-90.0, 90.0, ErrorMessage = "Широта должна быть от -90 до 90")]
        public double Latitude { get; set; }

        [Required(ErrorMessage = "Долгота обязательна")]
        [Range(-180.0, 180.0, ErrorMessage = "Долгота должна быть от -180 до 180")]
        public double Longitude { get; set; }

        [Required(ErrorMessage = "Адрес обязателен")]
        [StringLength(300, ErrorMessage = "Адрес не должен превышать 300 символов")]
        public string AddressText { get; set; }
    }
}