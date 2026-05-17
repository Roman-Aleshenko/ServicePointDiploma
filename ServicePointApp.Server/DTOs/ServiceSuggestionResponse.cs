namespace ServicePoint.DTOs
{
    public class ServiceSuggestionResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string PerformerName { get; set; }
        public string? PerformerCity { get; set; }
        public string? CategoryName { get; set; }
        public bool IsRemote { get; set; }
    }
}
