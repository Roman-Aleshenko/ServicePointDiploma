using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    public enum UserRole
    {
        User,
        Admin
    }

    [Table("UserAccounts")]
    public class UserAccount
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }



        [Column("Name")]
        public string? Name { get; set; }

        [Column("Email")]
        public string? Email { get; set; }

        [Column("PasswordHash")]
        public string? PasswordHash { get; set; }

        [Column("PhoneNumber")]
        public string? PhoneNumber { get; set; }

        [Column("City")]
        public string? City { get; set; }



        [Column("IsVerified")]
        public bool IsVerified { get; set; } = false;

        [Column("UserRole")]
        public UserRole Role { get; set; } = UserRole.User;



        [Column("AvatarUrl")]
        public string? AvatarUrl { get; set; }



        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("UpdatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;



        public Performer? PerformerProfile { get; set; }


        public ICollection<Service> Services { get; set; } = new List<Service>(); // нужно или нет не понятно
        public ICollection<Order> OrdersAsCustomer { get; set; } = new List<Order>();
        public ICollection<Review> ReviewsGiven { get; set; } = new List<Review>();
        public ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<VerificationCode> VerificationCodes { get; set; } = new List<VerificationCode>();
    }
}
