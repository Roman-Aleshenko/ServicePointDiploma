namespace ServicePoint.DTOs
{
    public class AvailableSlotResponse
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public DateTime EarliestStart { get; set; }
        public DateTime LatestStart { get; set; }
    }
}