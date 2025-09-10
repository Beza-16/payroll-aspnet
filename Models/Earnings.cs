using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class Earnings
    {
        [Key]
        [Column(TypeName = "uniqueidentifier")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid EarningID { get; set; }

        [Required]
        [Column(TypeName = "uniqueidentifier")]
        public Guid EmployeeID { get; set; }

        [Required]
        [Column(TypeName = "uniqueidentifier")]
        public Guid PeriodID { get; set; }

        [Required]
        [Column(TypeName = "uniqueidentifier")]
        public Guid EarningTypeID { get; set; }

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
        public string Status { get; set; } = "Draft";

        [Column(TypeName = "NVARCHAR(MAX)")]
        public string? Remarks { get; set; }

        [Required]
        [Column(TypeName = "bit")]
        public bool IsBasic { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "NVARCHAR(50)")]
        public string? Taxability { get; set; } = "Taxable";

        [Column(TypeName = "DECIMAL(5,4)")]
        public decimal? TaxableRate { get; set; }

        [Required]
        [Column(TypeName = "datetime2(7)")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Column(TypeName = "datetime2(7)")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey("EmployeeID")]
        public Employee Employee { get; set; } = null!;

        [ForeignKey("PeriodID")]
        public Period Period { get; set; } = null!;

        [ForeignKey("EarningTypeID")]
        public EarningType EarningType { get; set; } = null!;
    }
}