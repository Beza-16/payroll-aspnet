using System;
using System.ComponentModel.DataAnnotations;

namespace PayrollSystem.DTOs
{
    public class EarningsDto
    {
        [Required]
        public Guid EarningID { get; set; }

        [Required]
        public Guid EmployeeID { get; set; }

        [Required]
        public Guid PeriodID { get; set; }

        [Required]
        public Guid EarningTypeID { get; set; }

        [Required]
        [Range(0.01, 100000000, ErrorMessage = "Amount must be between 0.01 and 100,000,000")]
        public decimal Amount { get; set; }

        public bool IsFixedAmount { get; set; } = true;

        public decimal? FixedAmount { get; set; }

        public string CalculationRule { get; set; } = "N/A";

        public string Taxability { get; set; } = "Taxable";

        public decimal? TaxableRate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Draft";

        public string? Remarks { get; set; }

        [Required]
        public bool IsBasic { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }
    }
}