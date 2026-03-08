using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductDefect
    {
        [Key]
        public int Defect_Id { get; set; }

        [Required]
        [ForeignKey(nameof(QualityControl))]
        public int QC_Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string DefectDescription { get; set; }

        [Required]
        [MaxLength(50)]
        public string DefectCategory { get; set; } // e.g., "Critical", "Major", "Minor"

        [Required]
        [MaxLength(50)]
        public string DefectStatus { get; set; } = "Open"; // Open, In Rework, Resolved, Accepted

        [MaxLength(1000)]
        public string ResolutionNotes { get; set; }

        [Range(0, int.MaxValue)]
        public int DefectQuantity { get; set; } = 1;

        [DataType(DataType.DateTime)]
        public DateTime IdentifiedDate { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? ResolvedDate { get; set; }

        [MaxLength(255)]
        public string ReportedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [NotMapped]
        public virtual QualityControl QualityControl { get; set; }
    }
}
