using System;
using System.ComponentModel.DataAnnotations;

namespace payroll.web.Models
{
    public class Leave
    {
        public Guid LeaveID { get; set; }
        public Guid EmployeeID { get; set; }
        public Guid LeaveTypeID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int NumberOfDays { get; set; }
        public bool? IsHalfDay { get; set; }
        public string? LeaveDescription { get; set; }
        public string? MedicalDocument { get; set; }
        public string? AttachmentFilePath { get; set; }
        public int Status { get; set; } // 0 = Pending, 1 = Approved, 2 = Rejected
        public string? RejectionReason { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Employee Employee { get; set; } = null!;
        public LeaveType LeaveType { get; set; } = null!;
        public User? ApprovedByUser { get; set; }
    }
}