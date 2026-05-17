using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    [Table("Reviews")]
    public class Review
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }


        
        [Column("FromUserId")]
        public int FromUserId { get; set; }

        [Column("ToPerformerId")]
        public int ToPerformerId { get; set; }



        [Column("Rating")]
        public int Rating { get; set; }

        [Column("Comment")]
        public string? Comment { get; set; }
         


        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        [Column("ReplyText")]
        public string? ReplyText { get; set; }

        [Column("ReplyDate")]
        public DateTime? ReplyDate { get; set; }

        [Column("ServiceId")]
        public int? ServiceId { get; set; }

        public UserAccount? FromUser { get; set; }
        public Performer? ToPerformer { get; set; }
        public Service? Service { get; set; }
    }
}
