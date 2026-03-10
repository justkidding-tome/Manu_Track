using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manu_Track.Services
{
    public interface IReportExportService
    {
        Task<byte[]> ExportToPdfAsync(ReportDataDto report);
        Task<byte[]> ExportToExcelAsync(ReportDataDto report);
        Task<byte[]> ExportToCsvAsync(ReportDataDto report);
        
        Task<byte[]> ExportProductionReportToPdfAsync(ProductionReportDto report);
        Task<byte[]> ExportProductionReportToExcelAsync(ProductionReportDto report);
        Task<byte[]> ExportProductionReportToCsvAsync(ProductionReportDto report);
        
        Task<byte[]> ExportSalesReportToPdfAsync(SalesReportDto report);
        Task<byte[]> ExportSalesReportToExcelAsync(SalesReportDto report);
        Task<byte[]> ExportSalesReportToCsvAsync(SalesReportDto report);
        
        Task<byte[]> ExportInventoryReportToPdfAsync(InventoryReportDto report);
        Task<byte[]> ExportInventoryReportToExcelAsync(InventoryReportDto report);
        Task<byte[]> ExportInventoryReportToCsvAsync(InventoryReportDto report);
    }

    public class ReportExportService : IReportExportService
    {
        public async Task<byte[]> ExportToPdfAsync(ReportDataDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("SYSTEM ANALYTICS REPORT");
                sb.AppendLine(new string('=', 80));
                sb.AppendLine($"Generated: {report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                if (report.Filters != null)
                {
                    sb.AppendLine("FILTER CRITERIA:");
                    if (report.Filters.StartDate.HasValue)
                        sb.AppendLine($"  Start Date: {report.Filters.StartDate:yyyy-MM-dd}");
                    if (report.Filters.EndDate.HasValue)
                        sb.AppendLine($"  End Date: {report.Filters.EndDate:yyyy-MM-dd}");
                    sb.AppendLine();
                }

                sb.AppendLine("KEY METRICS:");
                sb.AppendLine($"  Total Production Orders: {report.TotalProduction}");
                sb.AppendLine($"  Completed Orders: {report.CompletedOrders}");
                sb.AppendLine($"  Pending Orders: {report.PendingOrders}");
                sb.AppendLine($"  Production Completion Rate: {report.ProductionCompletion}%");
                sb.AppendLine();

                sb.AppendLine("INVENTORY:");
                sb.AppendLine($"  Total Items: {report.TotalInventoryItems}");
                sb.AppendLine($"  Total Inventory Value: ₱{report.TotalInventoryValue:N2}");
                sb.AppendLine();

                sb.AppendLine("SALES:");
                sb.AppendLine($"  Total Revenue: ₱{report.TotalSalesRevenue:N2}");
                sb.AppendLine($"  Average Sales Per Order: ₱{report.AverageSalesPerOrder:N2}");
                sb.AppendLine();

                sb.AppendLine("USERS:");
                sb.AppendLine($"  Total Users: {report.TotalUsers}");
                sb.AppendLine($"  Active Users: {report.ActiveUsers}");
                if (report.TotalUsers > 0)
                {
                    var activeRatio = (report.ActiveUsers * 100) / report.TotalUsers;
                    sb.AppendLine($"  Active User Ratio: {activeRatio}%");
                }

                sb.AppendLine();
                sb.AppendLine(new string('=', 80));
                sb.AppendLine("End of Report");

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportToExcelAsync(ReportDataDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("System Analytics Report");
                sb.AppendLine($"Generated Date,{report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                sb.AppendLine("Filter Criteria");
                if (report.Filters?.StartDate.HasValue == true)
                    sb.AppendLine($"Start Date,{report.Filters.StartDate:yyyy-MM-dd}");
                if (report.Filters?.EndDate.HasValue == true)
                    sb.AppendLine($"End Date,{report.Filters.EndDate:yyyy-MM-dd}");
                sb.AppendLine();

                sb.AppendLine("Key Metrics");
                sb.AppendLine("Metric,Value");
                sb.AppendLine($"Total Production Orders,{report.TotalProduction}");
                sb.AppendLine($"Completed Orders,{report.CompletedOrders}");
                sb.AppendLine($"Pending Orders,{report.PendingOrders}");
                sb.AppendLine($"Production Completion Rate (%),{report.ProductionCompletion}");
                sb.AppendLine($"Total Inventory Items,{report.TotalInventoryItems}");
                sb.AppendLine($"Total Inventory Value,₱{report.TotalInventoryValue:N2}");
                sb.AppendLine($"Total Sales Revenue,₱{report.TotalSalesRevenue:N2}");
                sb.AppendLine($"Average Sales Per Order,₱{report.AverageSalesPerOrder:N2}");
                sb.AppendLine($"Total Users,{report.TotalUsers}");
                sb.AppendLine($"Active Users,{report.ActiveUsers}");

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportToCsvAsync(ReportDataDto report)
        {
            return await ExportToExcelAsync(report);
        }

        public async Task<byte[]> ExportProductionReportToPdfAsync(ProductionReportDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("PRODUCTION REPORT");
                sb.AppendLine(new string('=', 100));
                sb.AppendLine($"Generated: {report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                if (report.Filters != null)
                {
                    sb.AppendLine("FILTER CRITERIA:");
                    if (!string.IsNullOrEmpty(report.Filters.ProductName))
                        sb.AppendLine($"  Product Name: {report.Filters.ProductName}");
                    if (!string.IsNullOrEmpty(report.Filters.Status))
                        sb.AppendLine($"  Status: {report.Filters.Status}");
                    if (report.Filters.StartDate.HasValue)
                        sb.AppendLine($"  Start Date: {report.Filters.StartDate:yyyy-MM-dd}");
                    if (report.Filters.EndDate.HasValue)
                        sb.AppendLine($"  End Date: {report.Filters.EndDate:yyyy-MM-dd}");
                    sb.AppendLine();
                }

                sb.AppendLine("SUMMARY:");
                sb.AppendLine($"  Total Orders: {report.TotalOrders}");
                sb.AppendLine($"  Completed Orders: {report.CompletedOrders}");
                sb.AppendLine($"  Pending Orders: {report.PendingOrders}");
                sb.AppendLine($"  Total Quantity: {report.TotalQuantity}");
                sb.AppendLine($"  Total Revenue: ₱{report.TotalRevenue:N2}");
                sb.AppendLine($"  Average Progress: {report.AverageProgress}%");
                sb.AppendLine();

                sb.AppendLine("PRODUCTION ORDERS:");
                sb.AppendLine(new string('-', 100));
                sb.AppendLine(string.Format("{0,-8} {1,-15} {2,-25} {3,-8} {4,-12} {5,-15} {6,-15}",
                    "Order #", "Order Number", "Product Name", "Qty", "Status", "Progress", "Revenue"));
                sb.AppendLine(new string('-', 100));

                foreach (var order in report.Orders ?? new List<ProductionOrderDetailDto>())
                {
                    sb.AppendLine(string.Format("{0,-8} {1,-15} {2,-25} {3,-8} {4,-15} {5,-14}% ₱{6,-12:N2}",
                        order.OrderId,
                        order.OrderNumber,
                        order.ProductName,
                        order.Quantity,
                        order.Status,
                        order.Progress,
                        order.Revenue
                    ));
                }

                sb.AppendLine();
                sb.AppendLine(new string('=', 100));
                sb.AppendLine("End of Report");

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportProductionReportToExcelAsync(ProductionReportDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("Production Report");
                sb.AppendLine($"Generated Date,{report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                sb.AppendLine("Filter Criteria");
                if (!string.IsNullOrEmpty(report.Filters?.ProductName))
                    sb.AppendLine($"Product Name,{report.Filters.ProductName}");
                if (!string.IsNullOrEmpty(report.Filters?.Status))
                    sb.AppendLine($"Status,{report.Filters.Status}");
                sb.AppendLine();

                sb.AppendLine("Summary");
                sb.AppendLine("Metric,Value");
                sb.AppendLine($"Total Orders,{report.TotalOrders}");
                sb.AppendLine($"Completed Orders,{report.CompletedOrders}");
                sb.AppendLine($"Pending Orders,{report.PendingOrders}");
                sb.AppendLine($"Total Quantity,{report.TotalQuantity}");
                sb.AppendLine($"Total Revenue,₱{report.TotalRevenue:N2}");
                sb.AppendLine($"Average Progress (%),{report.AverageProgress}");
                sb.AppendLine();

                sb.AppendLine("Production Orders");
                sb.AppendLine("Order ID,Order Number,Product Name,Quantity,Status,Progress (%),Revenue,Created Date,Due Date,Completed Date");
                foreach (var order in report.Orders ?? new List<ProductionOrderDetailDto>())
                {
                    sb.AppendLine($"{order.OrderId},{order.OrderNumber},\"{order.ProductName}\",{order.Quantity},{order.Status},{order.Progress},₱{order.Revenue:N2},{order.CreatedDate:yyyy-MM-dd},{order.DueDate:yyyy-MM-dd},{(order.CompletedDate?.ToString("yyyy-MM-dd") ?? "N/A")}");
                }

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportProductionReportToCsvAsync(ProductionReportDto report)
        {
            return await ExportProductionReportToExcelAsync(report);
        }

        public async Task<byte[]> ExportSalesReportToPdfAsync(SalesReportDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("SALES REPORT");
                sb.AppendLine(new string('=', 100));
                sb.AppendLine($"Generated: {report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                if (report.Filters != null && (report.Filters.StartDate.HasValue || report.Filters.EndDate.HasValue))
                {
                    sb.AppendLine("FILTER CRITERIA:");
                    if (report.Filters.StartDate.HasValue)
                        sb.AppendLine($"  Start Date: {report.Filters.StartDate:yyyy-MM-dd}");
                    if (report.Filters.EndDate.HasValue)
                        sb.AppendLine($"  End Date: {report.Filters.EndDate:yyyy-MM-dd}");
                    sb.AppendLine();
                }

                sb.AppendLine("SUMMARY:");
                sb.AppendLine($"  Total Transactions: {report.TotalTransactions}");
                sb.AppendLine($"  Total Revenue: ₱{report.TotalRevenue:N2}");
                sb.AppendLine($"  Total Tax Collected: ₱{report.TotalTaxCollected:N2}");
                sb.AppendLine($"  Average Transaction Value: ₱{report.AverageTransactionValue:N2}");
                sb.AppendLine();

                sb.AppendLine("SALES TRANSACTIONS:");
                sb.AppendLine(new string('-', 100));
                sb.AppendLine(string.Format("{0,-8} {1,-15} {2,-20} {3,-13} {4,-13} {5,-13} {6,-12}",
                    "Trans #", "Transaction #", "Customer", "Subtotal", "Tax", "Total", "Payment"));
                sb.AppendLine(new string('-', 100));

                foreach (var transaction in report.Transactions ?? new List<SalesTransactionDetailDto>())
                {
                    sb.AppendLine(string.Format("{0,-8} {1,-15} {2,-20} ₱{3,-11:N2} ₱{4,-11:N2} ₱{5,-11:N2} {6,-12}",
                        transaction.TransactionId,
                        transaction.TransactionNumber,
                        transaction.CustomerName.Substring(0, Math.Min(19, transaction.CustomerName.Length)),
                        transaction.Subtotal,
                        transaction.TaxAmount,
                        transaction.TotalAmount,
                        transaction.PaymentMethod
                    ));
                }

                sb.AppendLine();
                sb.AppendLine(new string('=', 100));
                sb.AppendLine("End of Report");

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportSalesReportToExcelAsync(SalesReportDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("Sales Report");
                sb.AppendLine($"Generated Date,{report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                sb.AppendLine("Summary");
                sb.AppendLine("Metric,Value");
                sb.AppendLine($"Total Transactions,{report.TotalTransactions}");
                sb.AppendLine($"Total Revenue,₱{report.TotalRevenue:N2}");
                sb.AppendLine($"Total Tax Collected,₱{report.TotalTaxCollected:N2}");
                sb.AppendLine($"Average Transaction Value,₱{report.AverageTransactionValue:N2}");
                sb.AppendLine();

                sb.AppendLine("Sales Transactions");
                sb.AppendLine("Transaction ID,Transaction Number,Customer Name,Transaction Date,Subtotal,Tax Amount,Total Amount,Payment Method,Items");
                foreach (var transaction in report.Transactions ?? new List<SalesTransactionDetailDto>())
                {
                    sb.AppendLine($"{transaction.TransactionId},{transaction.TransactionNumber},\"{transaction.CustomerName}\",{transaction.TransactionDate:yyyy-MM-dd HH:mm:ss},₱{transaction.Subtotal:N2},₱{transaction.TaxAmount:N2},₱{transaction.TotalAmount:N2},{transaction.PaymentMethod},{transaction.ItemCount}");
                }

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportSalesReportToCsvAsync(SalesReportDto report)
        {
            return await ExportSalesReportToExcelAsync(report);
        }

        public async Task<byte[]> ExportInventoryReportToPdfAsync(InventoryReportDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("INVENTORY REPORT");
                sb.AppendLine(new string('=', 120));
                sb.AppendLine($"Generated: {report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                if (report.Filters != null && !string.IsNullOrEmpty(report.Filters.Category))
                {
                    sb.AppendLine("FILTER CRITERIA:");
                    sb.AppendLine($"  Category: {report.Filters.Category}");
                    sb.AppendLine();
                }

                sb.AppendLine("SUMMARY:");
                sb.AppendLine($"  Total Items: {report.TotalItems}");
                sb.AppendLine($"  Total Quantity: {report.TotalQuantity}");
                sb.AppendLine($"  Total Inventory Value: ₱{report.TotalValue:N2}");
                sb.AppendLine($"  Low Stock Items: {report.LowStockItemsCount}");
                sb.AppendLine();

                sb.AppendLine("INVENTORY ITEMS:");
                sb.AppendLine(new string('-', 120));
                sb.AppendLine(string.Format("{0,-6} {1,-25} {2,-15} {3,-8} {4,-8} {5,-11} {6,-13} {7,-15}",
                    "ID", "Product", "Category", "Qty", "Min", "Unit Cost", "Total Value", "Status"));
                sb.AppendLine(new string('-', 120));

                foreach (var item in report.Items ?? new List<InventoryItemDetailDto>())
                {
                    sb.AppendLine(string.Format("{0,-6} {1,-25} {2,-15} {3,-8} {4,-8} ₱{5,-9:N2} ₱{6,-11:N2} {7,-15}",
                        item.InventoryId,
                        item.ProductName.Substring(0, Math.Min(24, item.ProductName.Length)),
                        item.Category,
                        item.CurrentQuantity,
                        item.MinimumQuantity,
                        item.UnitCost,
                        item.TotalValue,
                        item.Status
                    ));
                }

                sb.AppendLine();
                sb.AppendLine(new string('=', 120));
                sb.AppendLine("End of Report");

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportInventoryReportToExcelAsync(InventoryReportDto report)
        {
            return await Task.Run(() =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("Inventory Report");
                sb.AppendLine($"Generated Date,{report.GeneratedDate:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                if (report.Filters != null && !string.IsNullOrEmpty(report.Filters.Category))
                {
                    sb.AppendLine("Filter Criteria");
                    sb.AppendLine($"Category,{report.Filters.Category}");
                    sb.AppendLine();
                }

                sb.AppendLine("Summary");
                sb.AppendLine("Metric,Value");
                sb.AppendLine($"Total Items,{report.TotalItems}");
                sb.AppendLine($"Total Quantity,{report.TotalQuantity}");
                sb.AppendLine($"Total Inventory Value,₱{report.TotalValue:N2}");
                sb.AppendLine($"Low Stock Items,{report.LowStockItems}");
                sb.AppendLine();

                sb.AppendLine("Inventory Items");
                sb.AppendLine("Inventory ID,Product Name,Category,Current Quantity,Minimum Quantity,Unit Cost,Total Value,Location,Last Updated,Status");
                foreach (var item in report.Items ?? new List<InventoryItemDetailDto>())
                {
                    sb.AppendLine($"{item.InventoryId},\"{item.ProductName}\",{item.Category},{item.CurrentQuantity},{item.MinimumQuantity},₱{item.UnitCost:N2},₱{item.TotalValue:N2},\"{item.Location}\",{item.LastUpdated:yyyy-MM-dd HH:mm:ss},{item.Status}");
                }

                return Encoding.UTF8.GetBytes(sb.ToString());
            });
        }

        public async Task<byte[]> ExportInventoryReportToCsvAsync(InventoryReportDto report)
        {
            return await ExportInventoryReportToExcelAsync(report);
        }
    }
}
