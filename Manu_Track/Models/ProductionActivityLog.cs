using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductionActivityLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } // Production, Quality, Inventory, System

        [Required]
        [MaxLength(100)]
        public string EventType { get; set; } // Started, Completed, Alert, Error, Updated

        [Required]
        [MaxLength(500)]
        public string EventDetails { get; set; }

        [MaxLength(100)]
        public string? ReferenceId { get; set; } // Order ID, Batch ID, etc.

        [MaxLength(50)]
        public string? ReferenceType { get; set; } // ProductOrder, QualityControl, Inventory, etc.

        [ForeignKey("User")]
        public int? UserId { get; set; }

        [MaxLength(100)]
        public string? UserName { get; set; }

        public string? AdditionalData { get; set; } // JSON for extra details

        [Required]
        [MaxLength(20)]
        public string Severity { get; set; } = "Info"; // Info, Warning, Critical

        [MaxLength(50)]
        public string? IPAddress { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}
