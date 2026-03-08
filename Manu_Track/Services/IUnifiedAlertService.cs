using Manu_Track.Models;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Services
{
    /// <summary>
    /// Unified alert service combining low stock and material shortage alerts
    /// </summary>
    public interface IUnifiedAlertService
    {
        Task<List<UnifiedAlertDto>> GetAllAlertsAsync();
        Task<List<UnifiedAlertDto>> GetAlertsByPriorityAsync(string priority);
        Task<AlertSummaryDto> GetAlertSummaryAsync();
        Task<bool> AcknowledgeAlertAsync(int alertId, int userId, string alertType);
        Task<List<UnifiedAlertDto>> GetCriticalAlertsAsync();
    }

    public class UnifiedAlertService : IUnifiedAlertService
    {
        private readonly ApplicationDBContext _context;

        public UnifiedAlertService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<UnifiedAlertDto>> GetAllAlertsAsync()
        {
            var alerts = new List<UnifiedAlertDto>();

            // Get low stock alerts from inventory
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                .ToListAsync();

            foreach (var i in inventoryItems)
            {
                alerts.Add(new UnifiedAlertDto
                {
                    AlertId = i.Inventory_Id,
                    AlertType = "LowStock",
                    Title = $"Low Stock: {i.ProductItem.ProdName}",
                    Description = $"Current: {i.CurrentQuantity}, Minimum: {i.MinimumQuantity}",
                    Priority = CalculatePriority(i.CurrentQuantity, i.MinimumQuantity),
                    Status = i.CurrentQuantity == 0 ? "Critical" : "Alert",
                    CreatedAt = i.LastUpdatedAt,
                    Value = i.CurrentQuantity * (i.ProductItem?.UnitCost ?? 0),
                    Category = i.Category
                });
            }

            // Get material shortage alerts
            var shortageAlerts = await _context.MaterialShortageAlerts
                .Where(m => m.AlertStatus == "Active")
                .ToListAsync();

            foreach (var m in shortageAlerts)
            {
                alerts.Add(new UnifiedAlertDto
                {
                    AlertId = m.Alert_Id,
                    AlertType = "MaterialShortage",
                    Title = $"Material Shortage: {m.MaterialName}",
                    Description = $"Required: {m.RequiredQuantity}, Available: {m.AvailableQuantity}",
                    Priority = m.IsUrgent ? "Critical" : "High",
                    Status = m.AlertStatus,
                    CreatedAt = m.AlertDate,
                    Value = m.ShortageQuantity,
                    Category = "Production"
                });
            }

            return alerts.OrderByDescending(a => a.CreatedAt).ToList();
        }

        public async Task<List<UnifiedAlertDto>> GetCriticalAlertsAsync()
        {
            var alerts = await GetAllAlertsAsync();
            return alerts.Where(a => a.Priority == "Critical").ToList();
        }

        public async Task<List<UnifiedAlertDto>> GetAlertsByPriorityAsync(string priority)
        {
            var alerts = await GetAllAlertsAsync();
            return alerts.Where(a => a.Priority.Equals(priority, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public async Task<AlertSummaryDto> GetAlertSummaryAsync()
        {
            var allAlerts = await GetAllAlertsAsync();

            var summary = new AlertSummaryDto
            {
                TotalAlerts = allAlerts.Count,
                CriticalCount = allAlerts.Count(a => a.Priority == "Critical"),
                HighCount = allAlerts.Count(a => a.Priority == "High"),
                MediumCount = allAlerts.Count(a => a.Priority == "Medium"),
                LowCount = allAlerts.Count(a => a.Priority == "Low"),
                LowStockCount = allAlerts.Count(a => a.AlertType == "LowStock"),
                MaterialShortageCount = allAlerts.Count(a => a.AlertType == "MaterialShortage"),
                TotalValueAtRisk = allAlerts.Sum(a => a.Value),
                ByCategory = allAlerts
                    .GroupBy(a => a.Category ?? "Uncategorized")
                    .Select(g => new CategoryAlertDetail
                    {
                        Category = g.Key,
                        AlertCount = g.Count(),
                        ValueAtRisk = g.Sum(a => a.Value),
                        Priority = g.Max(a => a.Priority)
                    })
                    .OrderByDescending(c => c.AlertCount)
                    .ToList()
            };

            return summary;
        }

        public async Task<bool> AcknowledgeAlertAsync(int alertId, int userId, string alertType)
        {
            if (alertType.Equals("MaterialShortage", StringComparison.OrdinalIgnoreCase))
            {
                var alert = await _context.MaterialShortageAlerts.FindAsync(alertId);
                if (alert == null) return false;

                alert.AlertStatus = "Acknowledged";
                await _context.SaveChangesAsync();
                return true;
            }

            return true;
        }

        private string CalculatePriority(int currentQuantity, int minimumQuantity)
        {
            if (currentQuantity == 0)
                return "Critical";

            var percentage = (double)currentQuantity / minimumQuantity * 100;

            return percentage switch
            {
                <= 25 => "Critical",
                <= 50 => "High",
                <= 75 => "Medium",
                _ => "Low"
            };
        }
    }

    public class UnifiedAlertDto
    {
        public int AlertId { get; set; }
        public string AlertType { get; set; } // LowStock, MaterialShortage
        public string Title { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal Value { get; set; }
        public string Category { get; set; }
    }

    public class AlertSummaryDto
    {
        public int TotalAlerts { get; set; }
        public int CriticalCount { get; set; }
        public int HighCount { get; set; }
        public int MediumCount { get; set; }
        public int LowCount { get; set; }
        public int LowStockCount { get; set; }
        public int MaterialShortageCount { get; set; }
        public decimal TotalValueAtRisk { get; set; }
        public List<CategoryAlertDetail> ByCategory { get; set; }
    }

    public class CategoryAlertDetail
    {
        public string Category { get; set; }
        public int AlertCount { get; set; }
        public decimal ValueAtRisk { get; set; }
        public string Priority { get; set; }
    }
}
