using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class SaleItem
    {
        [Key]
        public int SaleItem_Id { get; set; }

        [Required]
        [ForeignKey("SaleTransaction")]
        public int SaleTransaction_Id { get; set; }

        [Required]
        [ForeignKey("Inventory")]
        public int Inventory_Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string ProductName { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        // Navigation properties
        public SaleTransaction SaleTransaction { get; set; }
        public Inventory Inventory { get; set; }
    }
}
