namespace ServicePoint.DTOs
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public decimal TotalPrice { get; set; }
        public int TotalDurationMinutes { get; set; }
        public string Status { get; set; }
    }
}
