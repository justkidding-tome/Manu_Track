using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductItem
    {
        [Key]
        public int ProductItem_Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(255)]
        public string ProdName { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [MaxLength(100)]
        public string Category { get; set; }

        [MaxLength(100)]
        public string? Brand { get; set; }

        [MaxLength(255)]
        public string? Specifications { get; set; }

        [Required(ErrorMessage = "Unit is required")]
        [MaxLength(50)]
        public string Unit { get; set; }

        [Required(ErrorMessage = "Unit cost is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit cost must be greater than 0")]
        public decimal UnitCost { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Supplier { get; set; }

        [ForeignKey("SupplierEntity")]
        public int? Supplier_Id { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Archive fields
        public bool IsArchived { get; set; } = false;

        [DataType(DataType.DateTime)]
        public DateTime? ArchivedAt { get; set; }

        [MaxLength(255)]
        public string? ArchivedBy { get; set; }

        // Navigation properties
        public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
        public Supplier? SupplierEntity { get; set; }
    }
}
