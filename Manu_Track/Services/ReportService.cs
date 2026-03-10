using Manu_Track.Models;
using Manu_Track.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Manu_Track.Services
{
    public interface IReportService
    {
        Task<ReportDataDto> GenerateSystemReportAsync(ReportFilterDto filter);
        Task<ProductionReportDto> GenerateProductionReportAsync(ReportFilterDto filter);
        Task<SalesReportDto> GenerateSalesReportAsync(ReportFilterDto filter);
        Task<InventoryReportDto> GenerateInventoryReportAsync(ReportFilterDto filter);
    }

    public class ReportService : IReportService
    {
        private readonly ApplicationDBContext _context;

        public ReportService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<ReportDataDto> GenerateSystemReportAsync(ReportFilterDto filter)
        {
            try
            {
                var startDate = filter.StartDate?.Date ?? DateTime.UtcNow.AddMonths(-1).Date;
                var endDate = filter.EndDate?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

                var report = new ReportDataDto
                {
                    ReportTitle = "System Analytics Report",
                    GeneratedDate = DateTime.UtcNow,
                    Filters = filter,
                    TotalProduction = await _context.ProductOrders
                        .Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                        .CountAsync(),
                    CompletedOrders = await _context.ProductOrders
                        .Where(p => p.CompletedAt.HasValue && p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                        .CountAsync(),
                    PendingOrders = await _context.ProductOrders
                        .Where(p => !p.CompletedAt.HasValue && p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                        .CountAsync(),
                    TotalInventoryItems = await _context.Inventories.CountAsync(),
                    TotalInventoryValue = await _context.Inventories
                        .Include(i => i.ProductItem)
                        .SumAsync(x => (decimal?)(x.CurrentQuantity * x.ProductItem.UnitCost)) ?? 0,
                    TotalUsers = await _context.Users.CountAsync(),
                    ActiveUsers = await _context.Users.Where(u => u.IsActive).CountAsync(),
                    TotalSalesRevenue = await _context.ProductOrders
                        .Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                        .SumAsync(p => p.Sales),
                    AverageSalesPerOrder = await CalculateAverageSalesAsync(startDate, endDate),
                    ProductionCompletion = await CalculateProductionCompletionRateAsync(startDate, endDate)
                };

                return report;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating system report: {ex.Message}", ex);
            }
        }

        public async Task<ProductionReportDto> GenerateProductionReportAsync(ReportFilterDto filter)
        {
            try
            {
                var startDate = filter.StartDate?.Date ?? DateTime.UtcNow.AddMonths(-1).Date;
                var endDate = filter.EndDate?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

                var query = _context.ProductOrders
                    .Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived);

                if (!string.IsNullOrEmpty(filter.ProductName))
                {
                    query = query.Where(p => p.ProductName.Contains(filter.ProductName));
                }

                if (!string.IsNullOrEmpty(filter.Status))
                {
                    query = query.Where(p => p.CurrentStatus == filter.Status);
                }

                var orders = await query
                    .OrderByDescending(p => p.CreatedAt)
                    .Select(p => new
                    {
                        p.ProdOrder_Id,
                        p.OrderNumber,
                        p.ProductName,
                        p.Quantity,
                        p.Sales,
                        p.CreatedAt,
                        p.DueDate,
                        p.CompletedAt,
                        p.CurrentStatus,
                        p.OverallProgress,
                        p.EstimatedCompletionDate
                    })
                    .ToListAsync();

                return new ProductionReportDto
                {
                    ReportTitle = "Production Report",
                    GeneratedDate = DateTime.UtcNow,
                    Filters = filter,
                    TotalOrders = orders.Count,
                    CompletedOrders = orders.Count(o => o.CompletedAt.HasValue),
                    PendingOrders = orders.Count(o => !o.CompletedAt.HasValue),
                    TotalQuantity = orders.Sum(o => o.Quantity),
                    TotalRevenue = orders.Sum(o => o.Sales),
                    AverageProgress = orders.Any() ? (int)orders.Average(o => o.OverallProgress) : 0,
                    Orders = orders.Select(o => new ProductionOrderDetailDto
                    {
                        OrderId = o.ProdOrder_Id,
                        OrderNumber = o.OrderNumber,
                        ProductName = o.ProductName,
                        Quantity = o.Quantity,
                        Revenue = o.Sales,
                        CreatedDate = o.CreatedAt,
                        DueDate = o.DueDate,
                        CompletedDate = o.CompletedAt,
                        Status = o.CurrentStatus,
                        Progress = o.OverallProgress,
                        EstimatedCompletion = o.EstimatedCompletionDate
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating production report: {ex.Message}", ex);
            }
        }

        public async Task<SalesReportDto> GenerateSalesReportAsync(ReportFilterDto filter)
        {
            try
            {
                var startDate = filter.StartDate?.Date ?? DateTime.UtcNow.AddMonths(-1).Date;
                var endDate = filter.EndDate?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

                var transactions = await _context.SaleTransactions
                    .Where(s => s.TransactionDate >= startDate && s.TransactionDate < endDate)
                    .Include(s => s.SaleItems)
                    .OrderByDescending(s => s.TransactionDate)
                    .ToListAsync();

                var totalRevenue = transactions.Sum(t => t.TotalAmount);
                var totalTransactions = transactions.Count;

                return new SalesReportDto
                {
                    ReportTitle = "Sales Report",
                    GeneratedDate = DateTime.UtcNow,
                    Filters = filter,
                    TotalTransactions = totalTransactions,
                    TotalRevenue = totalRevenue,
                    TotalTaxCollected = transactions.Sum(t => t.TaxAmount),
                    AverageTransactionValue = totalTransactions > 0 ? totalRevenue / totalTransactions : 0,
                    Transactions = transactions.Select(t => new SalesTransactionDetailDto
                    {
                        TransactionId = t.SaleTransaction_Id,
                        TransactionNumber = t.TransactionNumber,
                        CustomerName = t.CustomerName,
                        TransactionDate = t.TransactionDate,
                        Subtotal = t.Subtotal,
                        TaxAmount = t.TaxAmount,
                        TotalAmount = t.TotalAmount,
                        PaymentMethod = t.PaymentMethod,
                        ItemCount = t.SaleItems?.Count ?? 0
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating sales report: {ex.Message}", ex);
            }
        }

        public async Task<InventoryReportDto> GenerateInventoryReportAsync(ReportFilterDto filter)
        {
            try
            {
                IQueryable<Inventory> inventoryQuery = _context.Inventories
                    .Include(i => i.ProductItem);

                if (!string.IsNullOrEmpty(filter.Category))
                {
                    inventoryQuery = inventoryQuery.Where(i => i.Category == filter.Category);
                }

                var items = await inventoryQuery
                    .OrderBy(i => i.ProductItem.ProdName)
                    .ToListAsync();

                var lowStockItems = items.Where(i => i.CurrentQuantity <= i.MinimumQuantity).ToList();
                var totalValue = items.Sum(i => (decimal)i.CurrentQuantity * i.ProductItem.UnitCost);

                return new InventoryReportDto
                {
                    ReportTitle = "Inventory Report",
                    GeneratedDate = DateTime.UtcNow,
                    Filters = filter,
                    TotalItems = items.Count,
                    TotalQuantity = items.Sum(i => i.CurrentQuantity),
                    TotalValue = totalValue,
                    LowStockItems = lowStockItems.Count,
                    Items = items.Select(i => new InventoryItemDetailDto
                    {
                        InventoryId = i.Inventory_Id,
                        ProductName = i.ProductItem.ProdName,
                        Category = i.Category,
                        CurrentQuantity = i.CurrentQuantity,
                        MinimumQuantity = i.MinimumQuantity,
                        UnitCost = i.ProductItem.UnitCost,
                        TotalValue = i.CurrentQuantity * i.ProductItem.UnitCost,
                        Location = i.Location,
                        LastUpdated = i.LastUpdatedAt,
                        Status = i.CurrentQuantity <= i.MinimumQuantity ? "Low Stock" : "In Stock"
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating inventory report: {ex.Message}", ex);
            }
        }

        private async Task<decimal> CalculateAverageSalesAsync(DateTime startDate, DateTime endDate)
        {
            var totalSales = await _context.ProductOrders
                .Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                .SumAsync(p => p.Sales);

            var count = await _context.ProductOrders
                .Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                .CountAsync();

            return count > 0 ? totalSales / count : 0;
        }

        private async Task<int> CalculateProductionCompletionRateAsync(DateTime startDate, DateTime endDate)
        {
            var total = await _context.ProductOrders
                .Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                .CountAsync();

            if (total == 0) return 0;

            var completed = await _context.ProductOrders
                .Where(p => p.CompletedAt.HasValue && p.CreatedAt >= startDate && p.CreatedAt < endDate && !p.IsArchived)
                .CountAsync();

            return (int)Math.Round((decimal)(completed * 100) / total);
        }
    }
}
