using System.Text;

namespace Manu_Track.Services
{
    public interface IInventoryExportService
    {
        Task<byte[]> ExportStockLevelsToCsvAsync(string? category = null);
        Task<byte[]> ExportLowStockAlertsToCsvAsync();
        Task<byte[]> ExportStockMovementHistoryToCsvAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<byte[]> ExportInventoryValuationToCsvAsync();
        Task<string> GenerateStockLevelReportHtmlAsync(string? category = null);
    }
}
