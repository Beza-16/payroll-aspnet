using System;

namespace payroll.web.Models
{
    public class TaxRule
    {
        public Guid TaxRuleId { get; set; }
        public string Country { get; set; } = null!;
        public decimal MinIncome { get; set; }
        public decimal MaxIncome { get; set; }
        public decimal Rate { get; set; }
        public DateTime ActiveFrom { get; set; }
        public DateTime? ActiveTo { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}