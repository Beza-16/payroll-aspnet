using System;

namespace PayrollSystem.DTOs
{
    public class EmployeeSalaryMappingDto
    {
        public Guid MappingID { get; set; }
        public Guid EmployeeID { get; set; }
        public Guid? EarningID { get; set; }
        public Guid? DeductionID { get; set; }
        public decimal Amount { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}