using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class CreateOrderRequest
    {
        // Проверку на непустой список делаем в сервисе, так как DataAnnotations работают плохо с коллекциями.
        public List<int> ServiceIds { get; set; } = new();

        [Required(ErrorMessage = "Дата и время начала обязательны")]
        public DateTime StartTime { get; set; }

        [StringLength(300, ErrorMessage = "Адрес не должен превышать 300 символов")]
        public string? AddressText { get; set; }

        [Range(-90.0, 90.0, ErrorMessage = "Широта должна быть от -90 до 90")]
        public double? Latitude { get; set; }

        [Range(-180.0, 180.0, ErrorMessage = "Долгота должна быть от -180 до 180")]
        public double? Longitude { get; set; }

        public int? PerformerId { get; set; }
    }
}