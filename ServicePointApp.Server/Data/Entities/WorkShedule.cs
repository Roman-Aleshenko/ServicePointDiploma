using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServicePoint.Data.Entities
{
    [Table("WorkSchedules")]
    public class WorkSchedule
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("PerformerId")]
        public int PerformerId { get; set; }
        public Performer? Performer { get; set; }

        
        [Column("DayOfWeek")]
        public DayOfWeek DayOfWeek { get; set; }

        
        [Column("StartTime")]
        public TimeSpan StartTime { get; set; }

        [Column("EndTime")]
        public TimeSpan EndTime { get; set; }

        [Column("IsRemoteWork")]
        public bool IsRemoteWork { get; set; } 
    }
}