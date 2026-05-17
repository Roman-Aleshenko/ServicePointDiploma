namespace ServicePoint.DTOs
{
    public class ChangeWorkModeRequest
    {
        public bool IsRemoteWorker { get; set; }
        public string? Password { get; set; }

        public double? BusinessLatitude { get; set; }
        public double? BusinessLongitude { get; set; }
        public string? BusinessAddressText { get; set; }
    }
}