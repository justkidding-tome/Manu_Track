using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class QCInspectionPoint
    {
        [Key]
        public int InspectionPoint_Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string InspectionPointName { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [Required]
        [MaxLength(50)]
        public string Stage { get; set; } // e.g., "Raw Material", "Assembly", "Testing", "Packaging"

        [MaxLength(500)]
        public string AcceptanceCriteria { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }
    }
}
