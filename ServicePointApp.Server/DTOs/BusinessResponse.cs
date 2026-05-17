namespace ServicePoint.DTOs
{
    public class BusinessResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string AddressText { get; set; }
    }
}