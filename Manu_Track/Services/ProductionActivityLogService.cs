using Manu_Track.Models;
using Manu_Track.Models.DTOs;
using Manu_Track.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Manu_Track.Services
{
    public class ProductionActivityLogService : IProductionActivityLogService
    {
        private readonly IProductionActivityLogRepository _repository;
        private readonly ApplicationDBContext _context;

        public ProductionActivityLogService(
            IProductionActivityLogRepository repository,
            ApplicationDBContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task LogProductionEventAsync(string eventType, string details, string? referenceId, int? userId, string? userName, string severity = "Info")
        {
            var log = new ProductionActivityLog
            {
                Category = "Production",
                EventType = eventType,
                EventDetails = details,
                ReferenceId = referenceId,
                ReferenceType = "ProductOrder",
                UserId = userId,
                UserName = userName,
                Severity = severity,
                Timestamp = DateTime.UtcNow
            };

            await _repository.AddAsync(log);
        }

        public async Task LogQualityEventAsync(string eventType, string details, string? referenceId, int? userId, string? userName, string severity = "Info")
        {
            var log = new ProductionActivityLog
            {
                Category = "Quality",
                EventType = eventType,
                EventDetails = details,
                ReferenceId = referenceId,
                ReferenceType = "QualityControl",
                UserId = userId,
                UserName = userName,
                Severity = severity,
                Timestamp = DateTime.UtcNow
            };

            await _repository.AddAsync(log);
        }

        public async Task LogInventoryEventAsync(string eventType, string details, string? referenceId, int? userId, string? userName, string severity = "Info")
        {
            var log = new ProductionActivityLog
            {
                Category = "Inventory",
                EventType = eventType,
                EventDetails = details,
                ReferenceId = referenceId,
                ReferenceType = "Inventory",
                UserId = userId,
                UserName = userName,
                Severity = severity,
                Timestamp = DateTime.UtcNow
            };

            await _repository.AddAsync(log);
        }

        public async Task LogSystemEventAsync(string eventType, string details, string severity = "Info")
        {
            var log = new ProductionActivityLog
            {
                Category = "System",
                EventType = eventType,
                EventDetails = details,
                ReferenceType = "System",
                Severity = severity,
                Timestamp = DateTime.UtcNow
            };

            await _repository.AddAsync(log);
        }

        public async Task<List<ProductionActivityLogDto>> GetFilteredLogsAsync(
            DateTime? startDate, 
            DateTime? endDate, 
            string? category, 
            string? searchTerm)
        {
            var query = _context.ProductionActivityLogs.AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(l => l.Timestamp >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                var endOfDay = endDate.Value.AddDays(1).AddTicks(-1);
                query = query.Where(l => l.Timestamp <= endOfDay);
            }

            if (!string.IsNullOrEmpty(category) && category != "All Activities")
            {
                query = query.Where(l => l.Category == category);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(l => 
                    l.ReferenceId != null && l.ReferenceId.Contains(searchTerm) ||
                    l.EventDetails.Contains(searchTerm));
            }

            var logs = await query
                .OrderByDescending(l => l.Timestamp)
                .Take(100)
                .ToListAsync();

            return logs.Select(l => new ProductionActivityLogDto
            {
                Id = l.Id,
                Timestamp = l.Timestamp,
                Category = l.Category,
                EventType = l.EventType,
                EventDetails = l.EventDetails,
                ReferenceId = l.ReferenceId,
                ReferenceType = l.ReferenceType,
                UserName = l.UserName ?? "System",
                Severity = l.Severity,
                TimeAgo = GetTimeAgo(l.Timestamp)
            }).ToList();
        }

        public async Task<List<ProductionActivityLogDto>> GetRecentLogsAsync(int count)
        {
            var logs = await _repository.GetRecentAsync(count);

            return logs.Select(l => new ProductionActivityLogDto
            {
                Id = l.Id,
                Timestamp = l.Timestamp,
                Category = l.Category,
                EventType = l.EventType,
                EventDetails = l.EventDetails,
                ReferenceId = l.ReferenceId,
                ReferenceType = l.ReferenceType,
                UserName = l.UserName ?? "System",
                Severity = l.Severity,
                TimeAgo = GetTimeAgo(l.Timestamp)
            }).ToList();
        }

        public async Task<ProductionActivityLogDetailDto?> GetLogDetailsAsync(int logId)
        {
            var log = await _repository.GetByIdAsync(logId);
            if (log == null) return null;

            return new ProductionActivityLogDetailDto
            {
                Id = log.Id,
                Timestamp = log.Timestamp,
                Category = log.Category,
                EventType = log.EventType,
                EventDetails = log.EventDetails,
                ReferenceId = log.ReferenceId,
                ReferenceType = log.ReferenceType,
                UserId = log.UserId,
                UserName = log.UserName ?? "System",
                AdditionalData = log.AdditionalData,
                Severity = log.Severity,
                IPAddress = log.IPAddress,
                TransactionId = $"LOG-{log.Timestamp:yyyyMMdd}-{log.Id:D4}"
            };
        }

        public async Task<LogStatisticsDto> GetLogStatisticsAsync(DateTime? from)
        {
            var fromDate = from ?? DateTime.UtcNow.AddHours(-24);

            var logs = await _context.ProductionActivityLogs
                .Where(l => l.Timestamp >= fromDate)
                .ToListAsync();

            return new LogStatisticsDto
            {
                TotalLogs24h = logs.Count,
                CriticalLogs24h = logs.Count(l => l.Severity == "Critical"),
                ProductionLogs = logs.Count(l => l.Category == "Production"),
                QualityLogs = logs.Count(l => l.Category == "Quality"),
                InventoryLogs = logs.Count(l => l.Category == "Inventory"),
                SystemLogs = logs.Count(l => l.Category == "System")
            };
        }

        public async Task<byte[]> ExportToCsvAsync(DateTime? startDate, DateTime? endDate, string? category)
        {
            var logs = await GetFilteredLogsAsync(startDate, endDate, category, null);

            var csv = new StringBuilder();
            csv.AppendLine("Timestamp,Category,Event Type,Event Details,Reference ID,User Name,Severity");

            foreach (var log in logs)
            {
                csv.AppendLine($"\"{log.Timestamp:yyyy-MM-dd HH:mm:ss}\",\"{log.Category}\",\"{log.EventType}\",\"{log.EventDetails}\",\"{log.ReferenceId}\",\"{log.UserName}\",\"{log.Severity}\"");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        private string GetTimeAgo(DateTime timestamp)
        {
            var timeSpan = DateTime.UtcNow - timestamp;

            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes}m ago";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours}h ago";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays}d ago";
            
            return timestamp.ToString("MMM dd, yyyy");
        }
    }
}
