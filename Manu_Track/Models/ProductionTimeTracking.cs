using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductionTimeTracking
    {
        [Key]
        public int TimeTracking_Id { get; set; }

        [Required]
        [ForeignKey(nameof(ProductOrder))]
        public int ProdOrder_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Stage { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EstimatedStartDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EstimatedEndDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ActualStartDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ActualEndDate { get; set; }

        [Range(0, int.MaxValue)]
        public int EstimatedHours { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int ActualHours { get; set; } = 0;

        [Range(-100, 100)]
        public int VariancePercentage { get; set; } = 0; // Positive = delayed, Negative = ahead

        [MaxLength(1000)]
        public string DelayReason { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [NotMapped]
        public virtual ProductOrder ProductOrder { get; set; }
    }
}
