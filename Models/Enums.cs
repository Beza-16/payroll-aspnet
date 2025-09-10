namespace payroll.web.Models
{
    public enum AttendanceStatus
    {
        Present = 1,
        Absent = 2,
        Leave = 3,
        Late = 4,
        EarlyLeave = 5,
        HalfDay = 6,
        Overtime = 7
    }

    public enum DayType
    {
        Normal,
        Weekend,
        PublicHoliday
    }
}