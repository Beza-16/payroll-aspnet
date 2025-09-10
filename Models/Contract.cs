using System;

namespace payroll.web.Models
{
    public class Contract
    {
        public Guid ContractID { get; set; }
        public Guid EmployeeID { get; set; }
        public string ContractType { get; set; } = string.Empty;
        public int? ProbationPeriod { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Employee? Employee { get; set; }
    }
}