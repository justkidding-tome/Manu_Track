using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductionCostTracking
    {
        [Key]
        public int CostTracking_Id { get; set; }

        [Required]
        [ForeignKey(nameof(ProductOrder))]
        public int ProdOrder_Id { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MaterialCost { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal LaborCost { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal OverheadCost { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TotalActualCost { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal BudgetedCost { get; set; } = 0;

        [Range(-100, 100)]
        public decimal CostVariancePercentage { get; set; } = 0; // Positive = over budget

        [Range(0, int.MaxValue)]
        public int LaborHours { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal LaborRate { get; set; } = 0; // Cost per hour

        [MaxLength(1000)]
        public string Notes { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [NotMapped]
        public virtual ProductOrder ProductOrder { get; set; }
    }
}
