using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    [Table("Services")]
    public class Service
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Title")]
        public string Title { get; set; }

        [Column("Description")]
        public string? Description { get; set; }

        [Column("Duration")]
        public int DurationMinutes { get; set; }

        [Column("Price")]
        public decimal Price { get; set; }

        [Column("Currency")]
        public string Currency { get; set; } = "PLN";

        [Column("PerformerId")]
        public int PerformerId { get; set; }

        [ForeignKey(nameof(PerformerId))]
        public Performer Performer { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Column("IsRemote")]
        public bool IsRemote { get; set; }

        [Column("CategoryId")]
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        [Column("BufferMinutes")]
        public int BufferMinutes { get; set; } = 0;

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }

        [Column("BusinessId")]
        public int? BusinessId { get; set; }
        public Business? Business { get; set; }





        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
