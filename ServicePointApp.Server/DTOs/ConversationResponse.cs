namespace ServicePoint.DTOs
{
    public class ConversationResponse
    {
        public string Key { get; set; } = "";
        public int OtherUserId { get; set; }
        public string OtherUserName { get; set; } = "";
        public string LastMessage { get; set; } = "";
        public DateTime LastMessageAt { get; set; }
    }
}
