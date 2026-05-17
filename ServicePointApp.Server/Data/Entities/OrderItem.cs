using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    public class OrderItem
    {
        [Column("Id")]
        public int Id { get; set; }

        [Column("OrderId")]
        public int OrderId { get; set; }

        [Column("ServiceId")]
        public int ServiceId { get; set; }

        [Column("Price")]
        public decimal Price { get; set; }

        [Column("DurationMinutes")]
        public int DurationMinutes { get; set; }

        public Order Order { get; set; }
        public Service Service { get; set; }
    }
}
