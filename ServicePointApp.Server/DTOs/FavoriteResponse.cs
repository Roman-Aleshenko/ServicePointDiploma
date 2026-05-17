namespace ServicePoint.DTOs
{
    public class FavoriteResponse
    {
        public int ServiceId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; }
        public int DurationMinutes { get; set; }
        public int PerformerId { get; set; }
        public string PerformerName { get; set; }
        public double PerformerRating { get; set; }
        public int PerformerRatingCount { get; set; }
        public bool IsRemote { get; set; }
    }
}