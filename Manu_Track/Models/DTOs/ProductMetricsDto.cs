namespace Manu_Track.Models.DTOs
{
    public class ProductionMetricsDto
    {
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int DelayedOrders { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int ActiveTasks { get; set; }
        public int QualityIssues { get; set; }
        public int ResolvedIssues { get; set; }
        public double AverageCompletionTime { get; set; }
        public double ProductionEfficiency { get; set; }
    }

    public class TopProductDto
    {
        public string Product { get; set; }
        public int Count { get; set; }
        public decimal Revenue { get; set; }
    }

    public class DailyRevenueDto
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class SalesMetricsDto
    {
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal AverageSaleValue { get; set; }
        public List<TopProductDto> TopProducts { get; set; }
        public List<DailyRevenueDto> DailyRevenue { get; set; }
    }

    public class LowStockItemDto
    {
        public int ItemId { get; set; }
        public string ProductName { get; set; }
        public int CurrentQuantity { get; set; }
        public int MinimumQuantity { get; set; }
        public string Status { get; set; }
    }

    public class InventoryMetricsDto
    {
        public int TotalInventoryValue { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }
        public int InventoryHealth { get; set; }
        public List<LowStockItemDto> LowStockDetails { get; set; }
    }
}
