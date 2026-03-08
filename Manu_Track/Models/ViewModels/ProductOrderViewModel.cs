using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.ViewModels
{
    public class ProductOrderViewModel
    {
        public int ProdOrder_Id { get; set; }

        [Required(ErrorMessage = "Order number is required")]
        [MaxLength(100)]
        public string OrderNumber { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(255)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Sales amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Sales amount must be greater than 0")]
        [DataType(DataType.Currency)]
        public decimal Sales { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DueDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CompletedAt { get; set; }

        [MaxLength(1000)]
        public string Notes { get; set; }

        public int TaskCount { get; set; }

        public int IssueCount { get; set; }
    }
}
