namespace ServicePoint.DTOs
{
    public class ServiceResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; }
        public bool IsRemote { get; set; }
        public bool IsActive { get; set; }
        public int PerformerId { get; set; }
        public string PerformerName { get; set; }
        public double PerformerRating { get; set; }
        public int PerformerRatingCount { get; set; }
        public int PerformerCompletedOrders { get; set; }
        public string? PerformerCity { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? BusinessId { get; set; }
        public string? BusinessAddressText { get; set; }
    }
}
