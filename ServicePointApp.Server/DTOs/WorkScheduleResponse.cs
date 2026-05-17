namespace ServicePoint.DTOs
{
    public class WorkScheduleResponse
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsRemoteWork { get; set; }
    }
}