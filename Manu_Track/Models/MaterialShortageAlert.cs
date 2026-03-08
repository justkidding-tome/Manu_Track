using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class MaterialShortageAlert
    {
        [Key]
        public int Alert_Id { get; set; }

        [Required]
        [ForeignKey(nameof(ProductOrder))]
        public int ProdOrder_Id { get; set; }

        [Required]
        [ForeignKey(nameof(BillOfMaterial))]
        public int BOM_Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string MaterialName { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal RequiredQuantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal AvailableQuantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal ShortageQuantity { get; set; }

        [Required]
        [MaxLength(50)]
        public string AlertStatus { get; set; } = "Active"; // Active, Resolved, Acknowledged

        [MaxLength(1000)]
        public string ResolutionNotes { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AlertDate { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? ResolvedDate { get; set; }

        [Required]
        public bool IsUrgent { get; set; } = false;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [NotMapped]
        public virtual ProductOrder ProductOrder { get; set; }

        [NotMapped]
        public virtual BillOfMaterial BillOfMaterial { get; set; }
    }
}
