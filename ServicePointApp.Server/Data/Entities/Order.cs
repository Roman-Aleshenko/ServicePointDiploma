using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    public enum OrderStatus
    {
        Created,
        InProgress,
        Completed,
        Cancelled,
        PendingCompletion   // мастер нажал "Завершить", ждёт подтверждения клиента
    }

    [Table("Orders")]
    public class Order
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Column("PerformerId")]
        public int PerformerId { get; set; }

        [Column("StartTime")]
        public DateTime StartTime { get; set; }

        [Column("OrderStatus")]
        public OrderStatus Status { get; set; }

        [Column("TotalPrice")]
        public decimal TotalPrice { get; set; }

        [Column("TotalDurationMinutes")]
        public int TotalDurationMinutes { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CompletedAt")]
        public DateTime? CompletedAt { get; set; }

        [Column("Latitude")]
        public double? Latitude { get; set; }

        [Column("Longitude")]
        public double? Longitude { get; set; }

        [Column("AddressText")]
        public string? AddressText { get; set; }

        // ✅ НОВЫЕ ПОЛЯ
        [Column("CancellationReason")]
        public string? CancellationReason { get; set; }

        [Column("CancelledByPerformer")]
        public bool CancelledByPerformer { get; set; }


        [ForeignKey(nameof(CustomerId))]
        public UserAccount Customer { get; set; }

        [ForeignKey(nameof(PerformerId))]
        public Performer Performer { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}