namespace ServicePoint.DTOs
{
    public class AvailableSlotsRequest
    {
        public List<int> ServiceIds { get; set; } = new();
        public DateTime Date { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int? PerformerId { get; set; }
    }
}