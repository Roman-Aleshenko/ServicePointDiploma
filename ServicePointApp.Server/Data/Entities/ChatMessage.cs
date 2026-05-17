using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    [Table("ChatMessages")]
    public class ChatMessage
    {
        [Key]
        [Column("Id")]
        public long Id { get; set; }

        [Column("OrderId")]
        public int? OrderId { get; set; }

        [Column("SenderId")]
        public int SenderId { get; set; }       // заменили SenderUserId на SenderId

        [Column("ReceiverId")]
        public int ReceiverId { get; set; }     // заменили ReceiverUserId на ReceiverId

        [Column("Text")]
        public string Text { get; set; }

        [Column("SentAt")]
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [Column("IsRead")]
        public bool IsRead { get; set; } = false;

        public Order Order { get; set; }
        public UserAccount Sender { get; set; }
        public UserAccount Receiver { get; set; }
    }
}