namespace ServicePoint.DTOs
{
    public class ReviewResponse
    {
        public int Id { get; set; }
        public int FromUserId { get; set; }
        public string FromUserName { get; set; } = null!;
        public string? FromUserAvatarUrl { get; set; }
        public int ToPerformerId { get; set; }
        public string? ToPerformerName { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? ReplyText { get; set; }
        public DateTime? ReplyDate { get; set; }

        public bool IsEditable { get; set; }
        public int? ServiceId { get; set; }
        public string? ServiceTitle { get; set; }
    }
}
