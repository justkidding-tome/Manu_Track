using System.Text;
using Manu_Track.Models;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Services
{
    public class InventoryExportService : IInventoryExportService
    {
        private readonly ApplicationDBContext _context;

        public InventoryExportService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<byte[]> ExportStockLevelsToCsvAsync(string? category = null)
        {
            var query = _context.Inventories
                .Include(i => i.ProductItem)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category) && category != "All Categories")
            {
                query = query.Where(i => i.Category == category);
            }

            var items = await query.OrderBy(i => i.ProductItem.ProdName).ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Product Name,SKU,Category,Location,Current Qty,Min Qty,Unit Cost,Total Value,Status,Last Updated");

            foreach (var item in items)
            {
                var status = item.CurrentQuantity <= item.MinimumQuantity ? "Low Stock" : "Normal";
                var totalValue = item.CurrentQuantity * (item.ProductItem?.UnitCost ?? 0);

                sb.AppendLine($"\"{item.ProductItem?.ProdName}\",\"SKU-{item.ProductItem_Id:D5}\",\"{item.Category}\",\"{item.Location}\",{item.CurrentQuantity},{item.MinimumQuantity},{item.ProductItem?.UnitCost:F2},{totalValue:F2},\"{status}\",\"{item.LastUpdatedAt:yyyy-MM-dd HH:mm}\"");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportLowStockAlertsToCsvAsync()
        {
            var items = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                .OrderBy(i => i.CurrentQuantity)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Product Name,SKU,Category,Location,Current Qty,Min Qty,Shortage,Unit Cost,Value at Risk,Priority,Status");

            foreach (var item in items)
            {
                var shortage = item.MinimumQuantity - item.CurrentQuantity;
                var valueAtRisk = shortage * (item.ProductItem?.UnitCost ?? 0);
                var stockPercent = item.MinimumQuantity > 0 ? (double)item.CurrentQuantity / item.MinimumQuantity * 100 : 0;

                string priority = item.CurrentQuantity == 0 ? "Critical" :
                    stockPercent <= 25 ? "Critical" :
                    stockPercent <= 50 ? "High" : "Medium";

                string status = item.CurrentQuantity == 0 ? "Out of Stock" : "Low Stock";

                sb.AppendLine($"\"{item.ProductItem?.ProdName}\",\"SKU-{item.ProductItem_Id:D5}\",\"{item.Category}\",\"{item.Location}\",{item.CurrentQuantity},{item.MinimumQuantity},{shortage},{item.ProductItem?.UnitCost:F2},{valueAtRisk:F2},\"{priority}\",\"{status}\"");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportStockMovementHistoryToCsvAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.StockTransactions
                .Include(st => st.User)
                .Include(st => st.Inventory)
                    .ThenInclude(i => i.ProductItem)
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(st => st.TransactionDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(st => st.TransactionDate <= endDate.Value.AddDays(1));
            }

            var transactions = await query
                .OrderByDescending(st => st.TransactionDate)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Transaction ID,Date,Product Name,SKU,Type,Quantity,Reason,Performed By");

            foreach (var tx in transactions)
            {
                var userName = tx.User != null ? $"{tx.User.FirstName} {tx.User.LastName}" : "Unknown";
                sb.AppendLine($"{tx.StockTrans_Id},\"{tx.TransactionDate:yyyy-MM-dd HH:mm}\",\"{tx.Inventory?.ProductItem?.ProdName}\",\"SKU-{tx.Inventory?.ProductItem_Id:D5}\",\"{tx.TransactionType}\",{tx.Quantity},\"{EscapeCsv(tx.Reason)}\",\"{userName}\"");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportInventoryValuationToCsvAsync()
        {
            var items = await _context.Inventories
                .Include(i => i.ProductItem)
                .OrderByDescending(i => i.CurrentQuantity * (i.ProductItem != null ? i.ProductItem.UnitCost : 0))
                .ToListAsync();

            var totalValue = items.Sum(i => i.CurrentQuantity * (i.ProductItem?.UnitCost ?? 0));

            var sb = new StringBuilder();
            sb.AppendLine("Product Name,SKU,Category,Quantity,Unit Cost,Total Value,% of Total Value");

            foreach (var item in items)
            {
                var itemValue = item.CurrentQuantity * (item.ProductItem?.UnitCost ?? 0);
                var percentOfTotal = totalValue > 0 ? (itemValue / totalValue * 100) : 0;

                sb.AppendLine($"\"{item.ProductItem?.ProdName}\",\"SKU-{item.ProductItem_Id:D5}\",\"{item.Category}\",{item.CurrentQuantity},{item.ProductItem?.UnitCost:F2},{itemValue:F2},{percentOfTotal:F2}%");
            }

            sb.AppendLine();
            sb.AppendLine($"TOTAL,,,,,{totalValue:F2},100%");

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<string> GenerateStockLevelReportHtmlAsync(string? category = null)
        {
            var query = _context.Inventories
                .Include(i => i.ProductItem)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category) && category != "All Categories")
            {
                query = query.Where(i => i.Category == category);
            }

            var items = await query.OrderBy(i => i.ProductItem.ProdName).ToListAsync();
            var totalValue = items.Sum(i => i.CurrentQuantity * (i.ProductItem?.UnitCost ?? 0));
            var lowStockCount = items.Count(i => i.CurrentQuantity <= i.MinimumQuantity);

            var sb = new StringBuilder();
            sb.AppendLine(@"<!DOCTYPE html>
<html>
<head>
    <title>Inventory Stock Level Report</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        h1 { color: #333; }
        .summary { margin-bottom: 20px; padding: 15px; background: #f5f5f5; border-radius: 5px; }
        .summary-item { display: inline-block; margin-right: 30px; }
        .summary-label { font-size: 12px; color: #666; }
        .summary-value { font-size: 24px; font-weight: bold; color: #333; }
        table { width: 100%; border-collapse: collapse; margin-top: 20px; }
        th, td { padding: 10px; text-align: left; border-bottom: 1px solid #ddd; }
        th { background: #f8f9fa; font-weight: 600; font-size: 12px; text-transform: uppercase; }
        .low-stock { background: #ffebee; }
        .status-badge { padding: 4px 8px; border-radius: 4px; font-size: 11px; font-weight: 600; }
        .status-normal { background: #e8f5e9; color: #2e7d32; }
        .status-low { background: #ffebee; color: #c62828; }
        .footer { margin-top: 30px; font-size: 12px; color: #666; }
    </style>
</head>
<body>");

            sb.AppendLine($"<h1>Inventory Stock Level Report</h1>");
            sb.AppendLine($"<p>Generated on: {DateTime.Now:MMMM dd, yyyy HH:mm}</p>");

            sb.AppendLine(@"<div class='summary'>");
            sb.AppendLine($"<div class='summary-item'><div class='summary-label'>Total Items</div><div class='summary-value'>{items.Count}</div></div>");
            sb.AppendLine($"<div class='summary-item'><div class='summary-label'>Low Stock Items</div><div class='summary-value' style='color: #c62828;'>{lowStockCount}</div></div>");
            sb.AppendLine($"<div class='summary-item'><div class='summary-label'>Total Value</div><div class='summary-value'>?{totalValue:N2}</div></div>");
            sb.AppendLine("</div>");

            sb.AppendLine(@"<table>
<thead>
    <tr>
        <th>Product</th>
        <th>SKU</th>
        <th>Category</th>
        <th>Location</th>
        <th>Current Qty</th>
        <th>Min Qty</th>
        <th>Unit Cost</th>
        <th>Total Value</th>
        <th>Status</th>
    </tr>
</thead>
<tbody>");

            foreach (var item in items)
            {
                var isLowStock = item.CurrentQuantity <= item.MinimumQuantity;
                var rowClass = isLowStock ? "class='low-stock'" : "";
                var statusBadge = isLowStock
                    ? "<span class='status-badge status-low'>LOW STOCK</span>"
                    : "<span class='status-badge status-normal'>NORMAL</span>";
                var itemValue = item.CurrentQuantity * (item.ProductItem?.UnitCost ?? 0);

                sb.AppendLine($@"<tr {rowClass}>
    <td>{item.ProductItem?.ProdName}</td>
    <td>SKU-{item.ProductItem_Id:D5}</td>
    <td>{item.Category}</td>
    <td>{item.Location}</td>
    <td>{item.CurrentQuantity}</td>
    <td>{item.MinimumQuantity}</td>
    <td>?{item.ProductItem?.UnitCost:N2}</td>
    <td>?{itemValue:N2}</td>
    <td>{statusBadge}</td>
</tr>");
            }

            sb.AppendLine("</tbody></table>");
            sb.AppendLine($"<div class='footer'>Report generated by Manu_Track Inventory System</div>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

        private string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("\"", "\"\"").Replace("\n", " ").Replace("\r", "");
        }
    }
}
