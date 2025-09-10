using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class Deduction
    {
        [Key]
        [Column(TypeName = "uniqueidentifier")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid DeductionID { get; set; }

        [Required]
        [Column(TypeName = "uniqueidentifier")]
        public Guid EmployeeID { get; set; }

        [Required]
        [Column(TypeName = "uniqueidentifier")]
        public Guid PeriodID { get; set; }

        [Required]
        [Column(TypeName = "uniqueidentifier")]
        public Guid DeductionTypeID { get; set; }

        [Required]
        [Column(TypeName = "DECIMAL(18,2)")]
        public decimal Amount { get; set; } = 0.00m;

        [Column(TypeName = "date")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? EndDate { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "NVARCHAR(50)")]
        public string Status { get; set; } = "Draft"; // Changed from "Active" to "Draft"

        [Column(TypeName = "NVARCHAR(MAX)")]
        public string? Remarks { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("EmployeeID")]
        public Employee Employee { get; set; } = null!;

        [ForeignKey("PeriodID")]
        public Period Period { get; set; } = null!;

        [ForeignKey("DeductionTypeID")]
        public DeductionType DeductionType { get; set; } = null!;
    }
}