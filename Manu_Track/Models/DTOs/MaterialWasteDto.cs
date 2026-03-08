using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.DTOs
{
    /// <summary>
    /// DTO for recording material waste
    /// </summary>
    public class RecordWasteDto
    {
        [Required(ErrorMessage = "Product Order ID is required")]
        public int ProductOrder_Id { get; set; }

        [Required(ErrorMessage = "Inventory ID is required")]
        public int Inventory_Id { get; set; }

        [Required(ErrorMessage = "Quantity wasted is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal QuantityWasted { get; set; }

        [Required(ErrorMessage = "Waste reason is required")]
        [MaxLength(100)]
        public string WasteReason { get; set; }

        [MaxLength(50)]
        public string WasteCategory { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

        [MaxLength(100)]
        public string WastedBy { get; set; }
    }

    /// <summary>
    /// DTO for returning waste data
    /// </summary>
    public class MaterialWasteDto
    {
        public int Waste_Id { get; set; }
        public int ProductOrder_Id { get; set; }
        public string OrderNumber { get; set; }
        public int Inventory_Id { get; set; }
        public string MaterialName { get; set; }
        public decimal QuantityWasted { get; set; }
        public string Unit { get; set; }
        public string WasteReason { get; set; }
        public string WasteCategory { get; set; }
        public DateTime WasteDate { get; set; }
        public string Notes { get; set; }
        public string WastedBy { get; set; }
        public decimal EstimatedCost { get; set; }
    }

    /// <summary>
    /// DTO for waste metrics
    /// </summary>
    public class WasteMetricsDto
    {
        public int TotalWasteRecords { get; set; }
        public decimal TotalQuantityWasted { get; set; }
        public decimal TotalEstimatedCost { get; set; }
        public decimal WastePercentage { get; set; }
        public Dictionary<string, int> WasteByCategory { get; set; }
        public List<MaterialWasteDto> RecentWastes { get; set; }
    }
}
