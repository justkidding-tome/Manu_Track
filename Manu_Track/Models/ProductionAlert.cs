using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    /// <summary>
    /// Tracks production alerts and notifications
    /// </summary>
    public class ProductionAlert
    {
        [Key]
        public int Alert_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string AlertType { get; set; } // Bottleneck, MaterialPullRequired, CapacityExceeded, DelayWarning

        [MaxLength(100)]
        public string OrderNumber { get; set; }

        public int? OrderId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Message { get; set; }

        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? AcknowledgedAt { get; set; }

        [MaxLength(100)]
        public string AcknowledgedBy { get; set; }

        [MaxLength(500)]
        public string Resolution { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime? ResolvedAt { get; set; }
    }
}
