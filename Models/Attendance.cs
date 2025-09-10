using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class Attendance
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid AttendanceID { get; set; }

        [Required]
        public Guid EmployeeID { get; set; }

        [Required]
        public Guid PeriodID { get; set; }

        public Guid? ShiftID { get; set; }

        [Required]
        public TimeSpan InTime { get; set; }

        public TimeSpan? OutTime { get; set; }

        [Required]
        [Range(0, 5, ErrorMessage = "Status must be between 0 and 5.")]
        public int Status { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Required]
        public decimal WorkHours { get; set; }

        [Required]
        public int LateMinutes { get; set; }

        [Required]
        public int EarlyLeaveMinutes { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Required]
        public decimal OvertimeHours { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Column(TypeName = "decimal(10,8)")]
        public decimal? InLatitude { get; set; }

        [Column(TypeName = "decimal(11,8)")]
        public decimal? InLongitude { get; set; }

        [Column(TypeName = "decimal(10,8)")]
        public decimal? OutLatitude { get; set; }

        [Column(TypeName = "decimal(11,8)")]
        public decimal? OutLongitude { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? TimeInPhotoURL { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? TimeOutPhotoURL { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? Notes { get; set; }

        [Required]
        [Range(0, 2, ErrorMessage = "ApprovalStatus must be between 0 and 2.")]
        public int ApprovalStatus { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime UpdatedAt { get; set; }

        public Employee? Employee { get; set; }
        public Period? Period { get; set; }
        public ShiftSchedule? ShiftSchedule { get; set; }
    }
}