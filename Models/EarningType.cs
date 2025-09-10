using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class EarningType
    {
        [Key]
        [Column(TypeName = "uniqueidentifier")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid EarningTypeID { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "NVARCHAR(100)")]
        public string EarningTypeName { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "bit")]
        public bool IsTaxable { get; set; }

        [Column(TypeName = "NVARCHAR(255)")]
        public string? Description { get; set; }

        [Column(TypeName = "NVARCHAR(50)")]
        public string? CalculationRule { get; set; }

        [Required]
        [Column(TypeName = "bit")]
        public bool IsFixedAmount { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedAt { get; set; }
    }
}