namespace ServicePoint.DTOs
{
    public class PerformerRatingResponse
    {
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } = new();
    }
}
