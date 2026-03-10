using System;
using System.Collections.Generic;

namespace Manu_Track.Services
{
    public class ReportFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ProductName { get; set; }
        public string? Category { get; set; }
        public string? Status { get; set; }
        public string? SalesStaff { get; set; }
    }

    public class ReportDataDto
    {
        public string ReportTitle { get; set; }
        public DateTime GeneratedDate { get; set; }
        public ReportFilterDto Filters { get; set; }
        
        // Production Metrics
        public int TotalProduction { get; set; }
        public int CompletedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProductionCompletion { get; set; }
        
        // Inventory Metrics
        public int TotalInventoryItems { get; set; }
        public decimal TotalInventoryValue { get; set; }
        
        // Sales Metrics
        public decimal TotalSalesRevenue { get; set; }
        public decimal AverageSalesPerOrder { get; set; }
        
        // User Metrics
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
    }

    public class ProductionReportDto
    {
        public string ReportTitle { get; set; }
        public DateTime GeneratedDate { get; set; }
        public ReportFilterDto Filters { get; set; }
        
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
        public int AverageProgress { get; set; }
        
        public List<ProductionOrderDetailDto> Orders { get; set; } = new();
    }

    public class ProductionOrderDetailDto
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string Status { get; set; }
        public int Progress { get; set; }
        public DateTime? EstimatedCompletion { get; set; }
    }

    public class SalesReportDto
    {
        public string ReportTitle { get; set; }
        public DateTime GeneratedDate { get; set; }
        public ReportFilterDto Filters { get; set; }
        
        public int TotalTransactions { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalTaxCollected { get; set; }
        public decimal AverageTransactionValue { get; set; }
        
        public List<SalesTransactionDetailDto> Transactions { get; set; } = new();
    }

    public class SalesTransactionDetailDto
    {
        public int TransactionId { get; set; }
        public string TransactionNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public int ItemCount { get; set; }
    }

    public class InventoryReportDto
    {
        public string ReportTitle { get; set; }
        public DateTime GeneratedDate { get; set; }
        public ReportFilterDto Filters { get; set; }

        public int TotalItems { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public int LowStockItems { get; set; }

        public List<InventoryItemDetailDto> Items { get; set; } = new();
        public object LowStockItemsCount { get; internal set; }
    }

    public class InventoryItemDetailDto
    {
        public int InventoryId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public int CurrentQuantity { get; set; }
        public int MinimumQuantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalValue { get; set; }
        public string Location { get; set; }
        public DateTime LastUpdated { get; set; }
        public string Status { get; set; }
    }

    public class ReportRequestDto
    {
        public string ReportType { get; set; }
        public DateTime? SelectedDate { get; set; }
    }

    public class GenerateReportRequestDto
    {
        public string ReportType { get; set; } // "system", "production", "sales", "inventory"
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ProductName { get; set; }
        public string? Category { get; set; }
        public string? Status { get; set; }
        public string? SalesStaff { get; set; }
    }

    public class ExportReportRequestDto
    {
        public string ReportType { get; set; } // "system", "production", "sales", "inventory"
        public string ExportFormat { get; set; } // "pdf", "excel", "csv"
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ProductName { get; set; }
        public string? Category { get; set; }
        public string? Status { get; set; }
        public string? SalesStaff { get; set; }
    }
}
