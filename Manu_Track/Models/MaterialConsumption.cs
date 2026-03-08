using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class MaterialConsumption
    {
        [Key]
        public int MaterialConsumption_Id { get; set; }

        [Required]
        [ForeignKey("ProductOrder")]
        public int ProductOrder_Id { get; set; }

        [Required]
        [ForeignKey("Inventory")]
        public int Inventory_Id { get; set; }

        [Required(ErrorMessage = "Quantity consumed is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal QuantityConsumed { get; set; }

        [Required(ErrorMessage = "Consumption date is required")]
        [DataType(DataType.DateTime)]
        public DateTime ConsumptionDate { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string Notes { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ProductOrder ProductOrder { get; set; }
        public Inventory Inventory { get; set; }
    }
}
