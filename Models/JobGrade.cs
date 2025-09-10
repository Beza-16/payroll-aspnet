using System;

namespace payroll.web.Models
{
    public class JobGrade
    {
        public Guid JobGradeID { get; set; }
        public Guid EmployeeID { get; set; }
        public string Grade { get; set; } = string.Empty;
        public decimal SalaryScale { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Employee? Employee { get; set; }
    }
}