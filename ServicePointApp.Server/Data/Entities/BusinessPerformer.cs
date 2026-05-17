using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    [Table("BusinessPerformers")]
    public class BusinessPerformer
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("BusinessId")]
        public int BusinessId { get; set; }
        public Business Business { get; set; }

        [Column("PerformerId")]
        public int PerformerId { get; set; }
        public Performer Performer { get; set; }

        [Column("JoinedAt")]
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;
    }
}