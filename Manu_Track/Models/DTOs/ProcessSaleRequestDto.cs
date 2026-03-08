using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.DTOs
{
    public class ProcessSaleRequestDto
    {
        [Required]
        public string CustomerName { get; set; }

        public string CustomerContact { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount tendered must be greater than 0")]
        public decimal AmountTendered { get; set; }

        [Required]
        public List<SaleItemRequest> Items { get; set; } = new List<SaleItemRequest>();
    }

    public class SaleItemRequest
    {
        [Required]
        public int InventoryId { get; set; }

        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Category { get; set; }

        [Required]
        [Range(0.01, int.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}
