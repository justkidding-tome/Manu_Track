using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.DTOs
{
    /// <summary>
    /// DTO for creating production alerts
    /// </summary>
    public class CreateAlertDto
    {
        [Required]
        [MaxLength(50)]
        public string AlertType { get; set; }

        [MaxLength(100)]
        public string OrderNumber { get; set; }

        public int? OrderId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Message { get; set; }

        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } = "Medium";
    }

    /// <summary>
    /// DTO for acknowledging alerts
    /// </summary>
    public class AcknowledgeAlertDto
    {
        [Required]
        public int Alert_Id { get; set; }

        [MaxLength(500)]
        public string Resolution { get; set; }
    }

    /// <summary>
    /// DTO for returning alert data
    /// </summary>
    public class ProductionAlertDto
    {
        public int Alert_Id { get; set; }
        public string AlertType { get; set; }
        public string OrderNumber { get; set; }
        public int? OrderId { get; set; }
        public string Message { get; set; }
        public string Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AcknowledgedAt { get; set; }
        public string AcknowledgedBy { get; set; }
        public string Resolution { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string TimeSinceCreated { get; set; }
    }

    /// <summary>
    /// DTO for alert metrics
    /// </summary>
    public class AlertMetricsDto
    {
        public int TotalActiveAlerts { get; set; }
        public int CriticalAlerts { get; set; }
        public int HighPriorityAlerts { get; set; }
        public int MediumPriorityAlerts { get; set; }
        public int LowPriorityAlerts { get; set; }
        public Dictionary<string, int> AlertsByType { get; set; }
        public List<ProductionAlertDto> RecentAlerts { get; set; }
    }
}
