using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class Inventory
    {
        [Key]
        public int Inventory_Id { get; set; }

        [Required]
        [ForeignKey("ProductItem")]
        public int ProductItem_Id { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [MaxLength(100)]
        public string Category { get; set; }

        [Required(ErrorMessage = "Current quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Current quantity cannot be negative")]
        public int CurrentQuantity { get; set; }

        [Required(ErrorMessage = "Minimum quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Minimum quantity cannot be negative")]
        public int MinimumQuantity { get; set; }

        [MaxLength(200)]
        public string Location { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ProductItem ProductItem { get; set; }
        public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
    }
}
