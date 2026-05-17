using System.ComponentModel.DataAnnotations;

namespace ServicePoint.DTOs
{
    public class WorkScheduleRequest
    {
        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public bool IsRemoteWork { get; set; }
    }
}