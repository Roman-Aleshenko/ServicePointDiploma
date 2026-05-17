namespace ServicePoint.DTOs
{
    public class PerformerOrderResponse
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public decimal TotalPrice { get; set; }
        public int TotalDurationMinutes { get; set; }
        public string Status { get; set; }
        public string? AddressText { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CancellationReason { get; set; }
        public bool CancelledByPerformer { get; set; }
        public List<ServiceShortDto> Services { get; set; } = new();
    }

    public class ServiceShortDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }
}