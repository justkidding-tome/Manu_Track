using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class BillOfMaterial
    {
        [Key]
        public int BOM_Id { get; set; }

        [Required]
        [ForeignKey("ProductItem")]
        public int ProductItem_Id { get; set; }

        [Required(ErrorMessage = "Raw material selection is required")]
        [ForeignKey("RawMaterial")]
        public int RawMaterial_Id { get; set; }

        [Required(ErrorMessage = "Quantity required is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal QuantityRequired { get; set; }

        [Required(ErrorMessage = "Unit is required")]
        [MaxLength(50)]
        public string Unit { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

        // BOM Version and Status Management
        [Required]
        [MaxLength(50)]
        public string Version { get; set; } = "1.0";

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Draft"; // Draft, Active, Inactive, Obsolete

        [DataType(DataType.DateTime)]
        public DateTime? EffectiveDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ExpiryDate { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? ApprovedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ApprovedAt { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ProductItem ProductItem { get; set; }
        public ProductItem RawMaterial { get; set; }
    }
}
