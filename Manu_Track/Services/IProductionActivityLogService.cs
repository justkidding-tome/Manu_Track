using Manu_Track.Models.DTOs;

namespace Manu_Track.Services
{
    public interface IProductionActivityLogService
    {
        // Logging methods
        Task LogProductionEventAsync(string eventType, string details, string? referenceId, int? userId, string? userName, string severity = "Info");
        Task LogQualityEventAsync(string eventType, string details, string? referenceId, int? userId, string? userName, string severity = "Info");
        Task LogInventoryEventAsync(string eventType, string details, string? referenceId, int? userId, string? userName, string severity = "Info");
        Task LogSystemEventAsync(string eventType, string details, string severity = "Info");

        // Retrieval methods
        Task<List<ProductionActivityLogDto>> GetFilteredLogsAsync(DateTime? startDate, DateTime? endDate, string? category, string? searchTerm);
        Task<List<ProductionActivityLogDto>> GetRecentLogsAsync(int count);
        Task<ProductionActivityLogDetailDto?> GetLogDetailsAsync(int logId);
        Task<LogStatisticsDto> GetLogStatisticsAsync(DateTime? from);

        // Export methods
        Task<byte[]> ExportToCsvAsync(DateTime? startDate, DateTime? endDate, string? category);
    }
}
