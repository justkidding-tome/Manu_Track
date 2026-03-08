using Manu_Track.Models;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Services
{
    public class LowStockAlertService : ILowStockAlertService
    {
        private readonly ApplicationDBContext _context;

        public LowStockAlertService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<LowStockAlertDto>> GetLowStockAlertsAsync()
        {
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                .OrderBy(i => i.CurrentQuantity)
                .ToListAsync();

            return inventoryItems.Select(MapToAlertDto).ToList();
        }

        public async Task<List<LowStockAlertDto>> GetCriticalStockAlertsAsync()
        {
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.CurrentQuantity <= i.MinimumQuantity * 0.25) // 25% or less of minimum
                .OrderBy(i => i.CurrentQuantity)
                .ToListAsync();

            return inventoryItems.Select(MapToAlertDto).ToList();
        }

        public async Task<List<LowStockAlertDto>> GetOutOfStockItemsAsync()
        {
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.CurrentQuantity == 0)
                .ToListAsync();

            return inventoryItems.Select(MapToAlertDto).ToList();
        }

        public async Task<LowStockSummaryDto> GetAlertSummaryAsync()
        {
            var allItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .ToListAsync();

            var lowStockItems = allItems.Where(i => i.CurrentQuantity <= i.MinimumQuantity).ToList();

            var outOfStock = lowStockItems.Count(i => i.CurrentQuantity == 0);
            var critical = lowStockItems.Count(i => i.CurrentQuantity > 0 && i.CurrentQuantity <= i.MinimumQuantity * 0.25);
            var high = lowStockItems.Count(i => i.CurrentQuantity > i.MinimumQuantity * 0.25 && i.CurrentQuantity <= i.MinimumQuantity * 0.5);
            var medium = lowStockItems.Count(i => i.CurrentQuantity > i.MinimumQuantity * 0.5 && i.CurrentQuantity <= i.MinimumQuantity);

            var totalValueAtRisk = lowStockItems.Sum(i => 
                (i.MinimumQuantity - i.CurrentQuantity) * (i.ProductItem?.UnitCost ?? 0));

            var byCategory = lowStockItems
                .GroupBy(i => i.Category ?? "Uncategorized")
                .Select(g => new CategoryAlertSummary
                {
                    Category = g.Key,
                    AlertCount = g.Count(),
                    ValueAtRisk = g.Sum(i => (i.MinimumQuantity - i.CurrentQuantity) * (i.ProductItem?.UnitCost ?? 0))
                })
                .OrderByDescending(c => c.AlertCount)
                .ToList();

            return new LowStockSummaryDto
            {
                TotalAlerts = lowStockItems.Count,
                CriticalCount = critical,
                HighPriorityCount = high,
                MediumPriorityCount = medium,
                OutOfStockCount = outOfStock,
                TotalValueAtRisk = totalValueAtRisk,
                ByCategory = byCategory
            };
        }

        public async Task<bool> AcknowledgeAlertAsync(int inventoryId, int userId)
        {
            // For now, we'll just return true - in a full implementation,
            // you'd track acknowledged alerts in a separate table
            var inventory = await _context.Inventories.FindAsync(inventoryId);
            if (inventory == null) return false;

            // Log the acknowledgment as a note or in audit trail
            // This could be enhanced with a dedicated AlertAcknowledgment table
            return true;
        }

        public async Task<List<LowStockAlertDto>> GetAlertsByPriorityAsync(string priority)
        {
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                .ToListAsync();

            var alerts = inventoryItems.Select(MapToAlertDto).ToList();

            return priority.ToLower() switch
            {
                "critical" => alerts.Where(a => a.Priority == "Critical").ToList(),
                "high" => alerts.Where(a => a.Priority == "High").ToList(),
                "medium" => alerts.Where(a => a.Priority == "Medium").ToList(),
                "low" => alerts.Where(a => a.Priority == "Low").ToList(),
                _ => alerts
            };
        }

        private LowStockAlertDto MapToAlertDto(Inventory inventory)
        {
            var stockPercentage = inventory.MinimumQuantity > 0 
                ? (double)inventory.CurrentQuantity / inventory.MinimumQuantity * 100 
                : 0;

            string priority;
            string status;

            if (inventory.CurrentQuantity == 0)
            {
                priority = "Critical";
                status = "OutOfStock";
            }
            else if (stockPercentage <= 25)
            {
                priority = "Critical";
                status = "Critical";
            }
            else if (stockPercentage <= 50)
            {
                priority = "High";
                status = "Low";
            }
            else if (stockPercentage <= 75)
            {
                priority = "Medium";
                status = "Low";
            }
            else
            {
                priority = "Low";
                status = "Low";
            }

            // Calculate estimated days until stockout based on recent consumption
            int daysUntilStockout = CalculateDaysUntilStockout(inventory);

            return new LowStockAlertDto
            {
                InventoryId = inventory.Inventory_Id,
                ProductId = inventory.ProductItem_Id,
                ProductName = inventory.ProductItem?.ProdName ?? "Unknown",
                SKU = $"SKU-{inventory.ProductItem_Id:D5}",
                Category = inventory.Category ?? "Uncategorized",
                Location = inventory.Location ?? "Unknown",
                CurrentQuantity = inventory.CurrentQuantity,
                MinimumQuantity = inventory.MinimumQuantity,
                ReorderPoint = inventory.MinimumQuantity,
                UnitCost = inventory.ProductItem?.UnitCost ?? 0,
                StockValue = inventory.CurrentQuantity * (inventory.ProductItem?.UnitCost ?? 0),
                Priority = priority,
                Status = status,
                DaysUntilStockout = daysUntilStockout,
                StockPercentage = Math.Round(stockPercentage, 1),
                LastRestocked = inventory.LastUpdatedAt
            };
        }

        private int CalculateDaysUntilStockout(Inventory inventory)
        {
            // Simple estimation - in production, this would use historical consumption data
            if (inventory.CurrentQuantity == 0) return 0;
            
            // Assume average daily consumption of 5% of minimum quantity
            var estimatedDailyConsumption = Math.Max(1, inventory.MinimumQuantity * 0.05);
            return (int)Math.Floor(inventory.CurrentQuantity / estimatedDailyConsumption);
        }
    }
}
