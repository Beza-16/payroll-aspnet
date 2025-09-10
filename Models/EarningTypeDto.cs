using System;

namespace PayrollSystem.DTOs
{
    public class EarningTypeDto
    {
        public Guid EarningTypeID { get; set; }
        public string EarningTypeName { get; set; } = string.Empty;
        public bool IsTaxable { get; set; }
        public string? Description { get; set; }
        public string? CalculationRule { get; set; }
        public bool IsFixedAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}