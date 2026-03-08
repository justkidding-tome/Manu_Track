using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class SaleReturn
    {
        [Key]
        public int SaleReturn_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReturnNumber { get; set; }

        [MaxLength(50)]
        public string? ReceiptNumber { get; set; }

        [Required]
        [MaxLength(200)]
        public string CustomerName { get; set; }

        [Required]
        [MaxLength(20)]
        public string ReturnType { get; set; } // return, refund, exchange

        [Required]
        [MaxLength(50)]
        public string Reason { get; set; } // defective, wrong_item, not_as_described, damaged, other

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending, approved, completed, rejected

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ProcessedAt { get; set; }

        [ForeignKey("CreatedByUser")]
        public int CreatedBy { get; set; }

        [ForeignKey("ProcessedByUser")]
        public int? ProcessedBy { get; set; }

        // Optionally linked to a SaleTransaction
        [ForeignKey("SaleTransaction")]
        public int? SaleTransaction_Id { get; set; }

        // Navigation properties
        public User CreatedByUser { get; set; }
        public User? ProcessedByUser { get; set; }
        public SaleTransaction? SaleTransaction { get; set; }
    }
}
