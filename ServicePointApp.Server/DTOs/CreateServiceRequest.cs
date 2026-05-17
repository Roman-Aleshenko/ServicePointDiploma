using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class CreateServiceRequest
    {
        [Required(ErrorMessage = "Название услуги обязательно")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 150 символов")]
        public string Title { get; set; }

        [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Длительность обязательна")]
        [Range(5, 480, ErrorMessage = "Длительность услуги должна быть от 5 до 480 минут")]
        public int DurationMinutes { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0.01, 999999.99, ErrorMessage = "Цена должна быть положительным числом")]
        public decimal Price { get; set; }

        [RegularExpression("^[A-Z]{3}$", ErrorMessage = "Код валюты должен состоять из трёх заглавных букв (например, RUB)")]
        public string Currency { get; set; } = "RUB";

        [Range(1, int.MaxValue, ErrorMessage = "Идентификатор категории должен быть положительным числом")]
        public int CategoryId { get; set; }
    }
}