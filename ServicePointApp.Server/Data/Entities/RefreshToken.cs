using ServicePoint.Data.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("RefreshTokens")]
public class RefreshToken
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("Token")]
    public string Token { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("IsUsed")]
    public bool IsUsed { get; set; }

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [Column("UsedAt")]
    public DateTime? UsedAt { get; set; }

    [Column("Expirydate")]
    public DateTime ExpiryDate { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserAccount User { get; set; }
}