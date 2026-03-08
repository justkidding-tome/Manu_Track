using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class StockTransaction
    {
        [Key]
        public int StockTrans_Id { get; set; }

        [Required]
        [ForeignKey("Inventory")]
        public int Inventory_Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int User_Id { get; set; }

        [Required(ErrorMessage = "Transaction type is required")]
        [MaxLength(50)]
        public string TransactionType { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Inventory Inventory { get; set; }
        public User User { get; set; }
    }
}
