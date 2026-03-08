using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductIssue
    {
        [Key]
        public int ProductIssue_Id { get; set; }

        [Required]
        [ForeignKey("ProductOrder")]
        public int ProductOrder_Id { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Open";

        [DataType(DataType.DateTime)]
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? ResolvedAt { get; set; }

        // Navigation property
        public ProductOrder ProductOrder { get; set; }
    }
}
