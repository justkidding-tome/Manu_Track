using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.DTOs
{
    /// <summary>
    /// DTO for updating order priority
    /// </summary>
    public class UpdateOrderPriorityDto
    {
        [Required]
        public int ProdOrder_Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } // Low, Medium, High, Urgent
    }

    /// <summary>
    /// DTO for pre-production feasibility check
    /// </summary>
    public class FeasibilityCheckDto
    {
        [Required]
        public int ProdOrder_Id { get; set; }
    }

    /// <summary>
    /// DTO for feasibility check result
    /// </summary>
    public class FeasibilityResultDto
    {
        public int ProdOrder_Id { get; set; }
        public string OrderNumber { get; set; }
        public bool IsFeasible { get; set; }
        public List<MaterialAvailabilityDto> MaterialAvailability { get; set; }
        public string Notes { get; set; }
        public DateTime CheckDate { get; set; }
    }

    /// <summary>
    /// DTO for material availability in feasibility check
    /// </summary>
    public class MaterialAvailabilityDto
    {
        public string MaterialName { get; set; }
        public decimal RequiredQuantity { get; set; }
        public decimal AvailableQuantity { get; set; }
        public bool IsSufficient { get; set; }
        public decimal ShortageQuantity { get; set; }
        public string Unit { get; set; }
    }

    /// <summary>
    /// DTO for yield tracking
    /// </summary>
    public class UpdateYieldDto
    {
        [Required]
        public int ProdOrder_Id { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int ActualQuantity { get; set; }

        [Range(0, int.MaxValue)]
        public int? ScrapQuantity { get; set; }
    }

    /// <summary>
    /// DTO for yield metrics
    /// </summary>
    public class YieldMetricsDto
    {
        public int ProdOrder_Id { get; set; }
        public string OrderNumber { get; set; }
        public int PlannedQuantity { get; set; }
        public int ActualQuantity { get; set; }
        public int ScrapQuantity { get; set; }
        public decimal YieldPercentage { get; set; }
        public decimal ScrapPercentage { get; set; }
        public string Status { get; set; }
    }

    /// <summary>
    /// DTO for creating a new production order
    /// </summary>
    public class CreateProductionOrderDto
    {
        [Required]
        public int ProductItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [MaxLength(20)]
        public string? Priority { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}
