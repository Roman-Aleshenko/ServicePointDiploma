namespace ServicePoint.DTOs
{
    public class CustomerOrderResponse
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public decimal TotalPrice { get; set; }
        public int TotalDurationMinutes { get; set; }
        public string Status { get; set; }
        public string? AddressText { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int PerformerId { get; set; }
        public string PerformerName { get; set; }
        public string? CancellationReason { get; set; }
        public bool CancelledByPerformer { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ServiceShortDto> Services { get; set; } = new();
    }
}
