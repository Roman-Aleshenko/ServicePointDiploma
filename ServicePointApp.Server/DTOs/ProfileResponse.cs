namespace ServicePoint.DTOs
{
    public class ProfileResponse
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? City { get; set; }
        public string Role { get; set; } = "User";


        public int? PerformerId { get; set; }
        public double? Rating { get; set; }
        public int? RatingCount { get; set; }
        public int? CompletedOrdersCount { get; set; }
        public string? Description { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? Certificates { get; set; }
        public bool? IsRemoteWorker { get; set; }
        public double? BusinessLatitude { get; set; }
        public double? BusinessLongitude { get; set; }
        public string? BusinessAddressText { get; set; }
    }
}
