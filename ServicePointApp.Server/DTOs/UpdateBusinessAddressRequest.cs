using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class UpdateBusinessAddressRequest
    {
        [Required]
        [Range(-90.0, 90.0, ErrorMessage = "Широта должна быть от -90 до 90")]
        public double Latitude { get; set; }

        [Required]
        [Range(-180.0, 180.0, ErrorMessage = "Долгота должна быть от -180 до 180")]
        public double Longitude { get; set; }

        [Required(ErrorMessage = "Адрес обязателен")]
        [StringLength(300)]
        public string AddressText { get; set; }
    }
}