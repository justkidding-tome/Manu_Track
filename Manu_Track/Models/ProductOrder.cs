using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models
{
    public class ProductOrder
    {
        [Key]
        public int ProdOrder_Id { get; set; }

        [Required(ErrorMessage = "Order number is required")]
        [MaxLength(100)]
        public string OrderNumber { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(255)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Sales amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Sales amount must be greater than 0")]
        public decimal Sales { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Due date is required")]
        [DataType(DataType.DateTime)]
        public DateTime DueDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CompletedAt { get; set; }

        [MaxLength(1000)]
        public string Notes { get; set; }

        [Required]
        public bool IsArchived { get; set; } = false;

        // Phase 1 Enhancement: Status workflow tracking
        [MaxLength(50)]
        public string CurrentStatus { get; set; } = "Design"; // Design, RawMaterial, Assembly, Testing, Packaging, Ready, Completed

        [Range(0, 100)]
        public int OverallProgress { get; set; } = 0;

        [DataType(DataType.DateTime)]
        public DateTime? EstimatedCompletionDate { get; set; }

        // Quick Wins Enhancement: Priority Management
        [MaxLength(20)]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Urgent

        // Quick Wins Enhancement: Pre-production Feasibility Check
        public bool? MaterialsFeasible { get; set; }

        [MaxLength(500)]
        public string FeasibilityNotes { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FeasibilityCheckDate { get; set; }

        // Quick Wins Enhancement: Yield Tracking
        public int? ActualQuantity { get; set; } // Actual finished goods produced

        [Range(0, 100)]
        public decimal? YieldPercentage { get; set; } // (ActualQuantity / Quantity) * 100

        public int? ScrapQuantity { get; set; } // Quantity rejected during QC

        // Navigation properties
        public ICollection<ProductTask> ProductTasks { get; set; } = new List<ProductTask>();
        public ICollection<ProductIssue> ProductIssues { get; set; } = new List<ProductIssue>();
        public ICollection<ProductionStatus> ProductionStatuses { get; set; } = new List<ProductionStatus>();
        public ICollection<MaterialConsumption> MaterialConsumptions { get; set; } = new List<MaterialConsumption>();
        public ICollection<MaterialWaste> MaterialWastes { get; set; } = new List<MaterialWaste>();
    }
}
