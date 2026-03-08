using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.ViewModels
{
    public class StockTransactionViewModel
    {
        public int StockTrans_Id { get; set; }

        public int Inventory_Id { get; set; }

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
        public DateTime TransactionDate { get; set; }

        public string ProductName { get; set; }

        public string UserName { get; set; }

        public int CurrentInventoryLevel { get; set; }
    }
}
