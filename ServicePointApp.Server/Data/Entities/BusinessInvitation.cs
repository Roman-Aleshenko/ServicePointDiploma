using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    [Table("BusinessInvitations")]
    public class BusinessInvitation
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("BusinessId")]
        public int BusinessId { get; set; }
        public Business Business { get; set; }

        [Column("Email")]
        public string Email { get; set; } // почта приглашаемого мастера

        [Column("Token")]
        public string Token { get; set; } // уникальный токен

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("ExpiryDate")]
        public DateTime ExpiryDate { get; set; } // срок действия ссылки

        [Column("IsUsed")]
        public bool IsUsed { get; set; } = false;
    }
}