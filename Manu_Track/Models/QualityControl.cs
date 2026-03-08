using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class QualityControl
    {
        [Key]
        public int QC_Id { get; set; }

        [Required]
        [ForeignKey(nameof(ProductOrder))]
        public int ProdOrder_Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string InspectionType { get; set; } // e.g., "Visual", "Functional", "Dimensional"

        [Required]
        [MaxLength(50)]
        public string InspectionStatus { get; set; } = "Pending"; // Pending, In Progress, Completed

        [MaxLength(1000)]
        public string InspectionNotes { get; set; }

        [Required]
        public bool PassedQC { get; set; }

        [Required]
        public DateTime InspectionDate { get; set; } = DateTime.UtcNow;

        [MaxLength(255)]
        public string InspectedBy { get; set; } // Inspector name

        [Range(0, 100)]
        public int DefectPercentage { get; set; } = 0;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [NotMapped]
        public virtual ProductOrder ProductOrder { get; set; }
    }
}
