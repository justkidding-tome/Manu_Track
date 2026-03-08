using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models
{
    public class Supplier
    {
        [Key]
        public int Supplier_Id { get; set; }

        [Required(ErrorMessage = "Supplier name is required")]
        [MaxLength(255)]
        public string SupplierName { get; set; }

        [MaxLength(255)]
        public string? ContactPerson { get; set; }

        [MaxLength(255)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(50)]
        public string? Phone { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; } = false;

        [DataType(DataType.DateTime)]
        public DateTime? ArchivedAt { get; set; }

        [MaxLength(255)]
        public string? ArchivedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<ProductItem> ProductItems { get; set; } = new List<ProductItem>();
    }
}
