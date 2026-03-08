using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.ViewModels
{
    public class InventoryViewModel
    {
        public int Inventory_Id { get; set; }

        public int ProductItem_Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(255)]
        public string ProductName { get; set; }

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

        [DataType(DataType.Currency)]
        public decimal UnitCost { get; set; }

        public DateTime LastUpdatedAt { get; set; }

        public bool NeedsRestocking => CurrentQuantity <= MinimumQuantity;

        public decimal TotalValue => CurrentQuantity * UnitCost;
    }
}
