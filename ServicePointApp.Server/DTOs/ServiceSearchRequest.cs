using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class ServiceSearchRequest
    {
        [StringLength(100, ErrorMessage = "Поисковый запрос не должен превышать 100 символов")]
        public string? Query { get; set; }

        public int? CategoryId { get; set; }

        [Range(0.01, 999999.99, ErrorMessage = "Минимальная цена не может быть отрицательной")]
        public decimal? MinPrice { get; set; }

        [Range(0.01, 999999.99, ErrorMessage = "Максимальная цена не может быть отрицательной")]
        public decimal? MaxPrice { get; set; }

        public bool? IsRemote { get; set; }

        public string? City { get; set; }
    }
}