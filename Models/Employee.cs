using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class Employee
    {
        [Key]
        public Guid EmployeeID { get; set; } = Guid.NewGuid();

        [Required]
        public Guid CompanyID { get; set; }

        [Required]
        public Guid DepartmentID { get; set; }

        [Required]
        public Guid DesignationID { get; set; }

        [Required]
        public Guid BranchID { get; set; }

        [Required]
        public Guid location_id { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 2, ErrorMessage = "FullName must be between 2 and 255 characters.")]
        public string FullName { get; set; } = null!;

        [StringLength(20, ErrorMessage = "PhoneNumber must not exceed 20 characters.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }

        [StringLength(255, ErrorMessage = "Email must not exceed 255 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string? Email { get; set; }

        [Url(ErrorMessage = "Photo must be a valid URL if provided.")]
        [StringLength(255, ErrorMessage = "Photo URL must not exceed 255 characters.")]
        public string? Photo { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        [StringLength(50, ErrorMessage = "Recruitment must not exceed 50 characters.")]
        public string? Recruitment { get; set; }

        [StringLength(100, ErrorMessage = "RecruitmentType must not exceed 100 characters.")]
        public string? RecruitmentType { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "RecruitmentOption must not exceed 50 characters.")]
        public string RecruitmentOption { get; set; } = "Full-Time";

        [Required]
        [StringLength(50, ErrorMessage = "DepartmentType must not exceed 50 characters.")]
        public string DepartmentType { get; set; } = "Core";

        [Required]
        [StringLength(50, ErrorMessage = "EmploymentType must not exceed 50 characters.")]
        public string EmploymentType { get; set; } = "Permanent";

        [Required]
        [StringLength(50, ErrorMessage = "EmployeeType must not exceed 50 characters.")]
        public string EmployeeType { get; set; } = "Private"; // Private, Public, Military

        [Required]
        [StringLength(50, ErrorMessage = "Status must not exceed 50 characters.")]
        public string Status { get; set; } = "Active";

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Guid? UserID { get; set; }

        [ForeignKey("UserID")]
        public User? User { get; set; }

        [ForeignKey("CompanyID")]
        public Company? Company { get; set; }

        [ForeignKey("DepartmentID")]
        public Department? Department { get; set; }

        [ForeignKey("DesignationID")]
        public Designation? Designation { get; set; }

        [ForeignKey("BranchID")]
        public Branch? Branch { get; set; }

        [ForeignKey("location_id")]
        public Location? Location { get; set; }
    }
}