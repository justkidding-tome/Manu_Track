using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class AuditLog
    {
        [Key]
        public int Audit_Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int User_Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; }

        [MaxLength(100)]
        public string Module { get; set; }

        [MaxLength(100)]
        public string EntityType { get; set; }

        public int? EntityId { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        [MaxLength(1000)]
        public string Details { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string IPAddress { get; set; }

        // Navigation property
        public User User { get; set; }
    }
}
