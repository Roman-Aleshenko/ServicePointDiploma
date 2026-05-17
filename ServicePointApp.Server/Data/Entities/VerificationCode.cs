using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    public enum VerificationCodeType
    {
        EmailVerification = 1,
        PasswordReset = 2
    }

    [Table("VerificationCodes")]
    public class VerificationCode
    {
        [Key]
        [Column("Id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("Code")]
        [Required]
        public string Code { get; set; }

        [Column("UserId")]
        [Required]
        public int UserId { get; set; }

        [Column("Type")]
        public VerificationCodeType Type { get; set; }

        [Column("IsUsed")]
        public bool IsUsed { get; set; } = false;

        [Column("ExpiryDate")]
        public DateTime ExpiryDate { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("UsedAt")]
        public DateTime? UsedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserAccount User { get; set; }
    }
}