using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductionStatus
    {
        [Key]
        public int ProductionStatus_Id { get; set; }

        [Required]
        [ForeignKey("ProductOrder")]
        public int ProductOrder_Id { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [MaxLength(50)]
        public string Status { get; set; } // Design, RawMaterial, Assembly, Testing, Packaging, Ready, Completed

        [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
        public int ProgressPercentage { get; set; } = 0;

        [MaxLength(1000)]
        public string Notes { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime TransitionDate { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? ExpectedCompletionDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ActualCompletionDate { get; set; }

        // Navigation properties
        public ProductOrder ProductOrder { get; set; }
    }
}
