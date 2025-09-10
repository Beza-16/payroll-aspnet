// Models/OvertimeRate.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class OvertimeRate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid OvertimeRateID { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string DayType { get; set; } = string.Empty; // Normal, Rest, Public Holiday

        [Required]
        [Column(TypeName = "time(7)")]
        public TimeSpan StartTime { get; set; }

        [Required]
        [Column(TypeName = "time(7)")]
        public TimeSpan EndTime { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Multiplier { get; set; } // e.g., 1.5, 2.0, 2.5

        [Required]
        public Guid CreatedBy { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property for CreatedBy (linked to User)
        public User? User { get; set; }
    }
}