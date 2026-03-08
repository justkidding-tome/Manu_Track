using Manu_Track.Models;

namespace Manu_Track.Services
{
    public interface ILowStockAlertService
    {
        Task<List<LowStockAlertDto>> GetLowStockAlertsAsync();
        Task<List<LowStockAlertDto>> GetCriticalStockAlertsAsync();
        Task<List<LowStockAlertDto>> GetOutOfStockItemsAsync();
        Task<LowStockSummaryDto> GetAlertSummaryAsync();
        Task<bool> AcknowledgeAlertAsync(int inventoryId, int userId);
        Task<List<LowStockAlertDto>> GetAlertsByPriorityAsync(string priority);
    }

    public class LowStockAlertDto
    {
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int CurrentQuantity { get; set; }
        public int MinimumQuantity { get; set; }
        public int ReorderPoint { get; set; }
        public decimal UnitCost { get; set; }
        public decimal StockValue { get; set; }
        public string Priority { get; set; } = string.Empty; // Critical, High, Medium, Low
        public string Status { get; set; } = string.Empty; // OutOfStock, Critical, Low, Normal
        public int DaysUntilStockout { get; set; }
        public double StockPercentage { get; set; }
        public DateTime LastRestocked { get; set; }
        public bool IsAcknowledged { get; set; }
        public string AcknowledgedBy { get; set; } = string.Empty;
        public DateTime? AcknowledgedAt { get; set; }
    }

    public class LowStockSummaryDto
    {
        public int TotalAlerts { get; set; }
        public int CriticalCount { get; set; }
        public int HighPriorityCount { get; set; }
        public int MediumPriorityCount { get; set; }
        public int OutOfStockCount { get; set; }
        public decimal TotalValueAtRisk { get; set; }
        public List<CategoryAlertSummary> ByCategory { get; set; } = new();
    }

    public class CategoryAlertSummary
    {
        public string Category { get; set; } = string.Empty;
        public int AlertCount { get; set; }
        public decimal ValueAtRisk { get; set; }
    }
}
