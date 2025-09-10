using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payroll.web.Models
{
    public class DeductionType
    {
        [Key]
        [Column(TypeName = "uniqueidentifier")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid DeductionTypeID { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "NVARCHAR(100)")]
        public string DeductionTypeName { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "bit")]
        public bool IsTaxable { get; set; }

        [Column(TypeName = "NVARCHAR(MAX)")]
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