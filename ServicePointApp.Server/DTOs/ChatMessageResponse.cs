namespace ServicePoint.DTOs
{
    public class ChatMessageResponse
    {
        public long Id { get; set; }
        public int? OrderId { get; set; }
        public int SenderId { get; set; }
        public string? SenderName { get; set; }
        public int ReceiverId { get; set; }
        public string? ReceiverName { get; set; }
        public string Text { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }
}