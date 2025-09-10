using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class WorkArrangement
    {
        [Key]
        public Guid WorkArrangementID { get; set; }

        [Required]
        public Guid EmployeeID { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? PensionRate { get; set; }

        [Column(TypeName = "decimal(4,2)")]
        public decimal? StandardDailyHours { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        // Navigation property
        public Employee Employee { get; set; } = null!;
    }
}