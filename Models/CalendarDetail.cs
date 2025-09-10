using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class CalendarDetail
    {
        [Key]
        public Guid CalendarDetailID { get; set; }

        public Guid PeriodID { get; set; }

        [Column(TypeName = "date")]
        public DateTime CalendarDate { get; set; }

        [Column(TypeName = "varchar(20)")]
        [Required]
        public string DayName { get; set; } = null!;

        public bool IsWorkingDay { get; set; }

        public bool IsWeekend { get; set; }

        public bool IsPublicHoliday { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("PeriodID")]
        public virtual Period Period { get; set; } = null!;
    }
}