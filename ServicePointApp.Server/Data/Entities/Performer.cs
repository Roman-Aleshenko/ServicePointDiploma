using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    [Table("Performers")]
    public class Performer
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("UserId")]
        public int UserId { get; set; }

        [Column("Rating")]
        public double Rating { get; set; }

        [Column("RatingCount")]
        public int RatingCount { get; set; }

        [Column("CompletedOrdersCount")]
        public int CompletedOrdersCount { get; set; }

        [Column("Description")]
        public string? Description { get; set; }

        [Column("PortfolioUrl")]
        public string? PortfolioUrl { get; set; }

        [Column("Certificates")]
        public string? Certificates { get; set; }

        [Column("IsRemoteWorker")]
        public bool IsRemoteWorker { get; set; } = true;

        [Column("BusinessLatitude")]
        public double? BusinessLatitude { get; set; }

        [Column("BusinessLongitude")]
        public double? BusinessLongitude { get; set; }

        [Column("BusinessAddressText")]
        public string? BusinessAddressText { get; set; }


        public UserAccount? User { get; set; }

        public ICollection<Service> Services { get; set; } = new List<Service>();
        public ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
    }
}