using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class EmployeeSalaryMapping
    {
        [Key]
        public Guid MappingID { get; set; } = Guid.NewGuid();

        [Required]
        public Guid EmployeeID { get; set; }

        public Guid? EarningID { get; set; }

        public Guid? DeductionID { get; set; }

        [Column(TypeName = "DECIMAL(18,2)")]
        public decimal Amount { get; set; } = 0;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("EmployeeID")]
        public Employee? Employee { get; set; }

        [ForeignKey("EarningID")]
        public Earnings? Earning { get; set; }

        [ForeignKey("DeductionID")]
        public Deduction? Deduction { get; set; }
    }
}