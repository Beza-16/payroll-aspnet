using System;

namespace payroll.web.Models
{
    public class ShiftSchedule
    {
        public Guid ShiftID { get; set; }
        public Guid EmployeeID { get; set; }
        public string ShiftType { get; set; } = string.Empty;
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Employee? Employee { get; set; }
    }
}