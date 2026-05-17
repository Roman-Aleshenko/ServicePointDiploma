namespace ServicePoint.DTOs
{
    public class PublicPerformerProfileResponse
    {
        public int PerformerId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string? City { get; set; }
        public double Rating { get; set; }
        public int RatingCount { get; set; }
        public int CompletedOrdersCount { get; set; }
        public string? Description { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? Certificates { get; set; }
        public bool IsRemoteWorker { get; set; }
        public double? BusinessLatitude { get; set; }
        public double? BusinessLongitude { get; set; }
        public string? BusinessAddressText { get; set; }
    }
}