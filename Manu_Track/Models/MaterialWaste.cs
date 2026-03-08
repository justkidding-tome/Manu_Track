using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    /// <summary>
    /// Tracks material waste/scrap during production
    /// </summary>
    public class MaterialWaste
    {
        [Key]
        public int Waste_Id { get; set; }

        [Required]
        [ForeignKey(nameof(ProductOrder))]
        public int ProductOrder_Id { get; set; }

        [Required]
        [ForeignKey(nameof(Inventory))]
        public int Inventory_Id { get; set; }

        [Required(ErrorMessage = "Quantity wasted is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal QuantityWasted { get; set; }

        [Required(ErrorMessage = "Waste reason is required")]
        [MaxLength(100)]
        public string WasteReason { get; set; }

        [MaxLength(50)]
        public string WasteCategory { get; set; } // Damaged, Spillage, Quality Reject, Process Error, etc.

        [DataType(DataType.DateTime)]
        public DateTime WasteDate { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string Notes { get; set; }

        [MaxLength(100)]
        public string WastedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ProductOrder ProductOrder { get; set; }
        public Inventory Inventory { get; set; }
    }
}
