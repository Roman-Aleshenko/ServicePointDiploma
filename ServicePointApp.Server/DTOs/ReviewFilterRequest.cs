using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class ReviewFilterRequest
    {
        [RegularExpression("^(createdAt|rating)$", ErrorMessage = "Поле сортировки должно быть 'createdAt' или 'rating'")]
        public string SortBy { get; set; } = "createdAt";

        [RegularExpression("^(asc|desc)$", ErrorMessage = "Направление сортировки должно быть 'asc' или 'desc'")]
        public string SortOrder { get; set; } = "desc";

        [Range(1, 5, ErrorMessage = "Минимальный рейтинг должен быть от 1 до 5")]
        public int? MinRating { get; set; }

        [Range(1, 5, ErrorMessage = "Максимальный рейтинг должен быть от 1 до 5")]
        public int? MaxRating { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [StringLength(100, ErrorMessage = "Поисковый текст не должен превышать 100 символов")]
        public string? SearchText { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Номер страницы должен быть положительным числом")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Размер страницы должен быть от 1 до 100")]
        public int PageSize { get; set; } = 10;
    }
}