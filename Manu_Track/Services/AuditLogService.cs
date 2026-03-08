using Manu_Track.Models;
using Manu_Track.Models.ViewModels;
using Manu_Track.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Services
{
    public class AuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDBContext _context;

        public AuditLogService(IAuditLogRepository auditLogRepository, IHttpContextAccessor httpContextAccessor, ApplicationDBContext context)
        {
            _auditLogRepository = auditLogRepository;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public async Task LogActionAsync(
            int userId,
            string action,
            string module,
            string status = "Success",
            string entityType = null,
            int? entityId = null,
            string details = null)
        {
            try
            {
                var ipAddress = GetClientIpAddress();

                var auditLog = new AuditLog
                {
                    User_Id = userId,
                    Action = action,
                    Module = module,
                    Status = status,
                    EntityType = entityType,
                    EntityId = entityId,
                    Details = details,
                    IPAddress = ipAddress,
                    Timestamp = DateTime.UtcNow
                };

                await _auditLogRepository.AddAsync(auditLog);
                await _auditLogRepository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error logging audit trail: {ex.Message}");
            }
        }

        private string GetClientIpAddress()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null)
                return "Unknown";

            if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor))
            {
                var ips = forwardedFor.ToString().Split(',');
                if (ips.Length > 0)
                {
                    return ips[0].Trim();
                }
            }

            if (context.Request.Headers.TryGetValue("X-Real-IP", out var realIp))
            {
                return realIp.ToString();
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        public async Task<IEnumerable<AuditLogViewModel>> GetAuditLogsAsync(int pageNumber = 1, int pageSize = 50)
        {
            try
            {
                var logs = await _context.AuditLogs
                    .Include(a => a.User)
                    .OrderByDescending(a => a.Timestamp)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                
                var auditLogs = logs
                    .Select(a => new AuditLogViewModel
                    {
                        Audit_Id = a.Audit_Id,
                        User_Id = a.User_Id,
                        UserName = a.User != null ? $"{a.User.FirstName} {a.User.LastName}" : "Unknown",
                        Action = a.Action,
                        Module = a.Module,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        Status = a.Status,
                        Details = a.Details,
                        Timestamp = a.Timestamp,
                        IPAddress = a.IPAddress
                    })
                    .ToList();

                return auditLogs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving audit logs: {ex.Message}");
                return new List<AuditLogViewModel>();
            }
        }

        public async Task<IEnumerable<AuditLogViewModel>> GetAuditLogsByUserAsync(int userId)
        {
            try
            {
                var logs = await _auditLogRepository.GetLogsByUserAsync(userId);
                var auditLogs = logs
                    .Select(a => new AuditLogViewModel
                    {
                        Audit_Id = a.Audit_Id,
                        User_Id = a.User_Id,
                        UserName = a.User != null ? $"{a.User.FirstName} {a.User.LastName}" : "Unknown",
                        Action = a.Action,
                        Module = a.Module,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        Status = a.Status,
                        Details = a.Details,
                        Timestamp = a.Timestamp,
                        IPAddress = a.IPAddress
                    })
                    .ToList();

                return auditLogs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving audit logs for user: {ex.Message}");
                return new List<AuditLogViewModel>();
            }
        }

        public async Task<IEnumerable<AuditLogViewModel>> GetAuditLogsByModuleAsync(string module)
        {
            try
            {
                var logs = await _context.AuditLogs
                    .Include(a => a.User)
                    .Where(a => a.Module == module)
                    .OrderByDescending(a => a.Timestamp)
                    .ToListAsync();
                
                var auditLogs = logs
                    .Select(a => new AuditLogViewModel
                    {
                        Audit_Id = a.Audit_Id,
                        User_Id = a.User_Id,
                        UserName = a.User != null ? $"{a.User.FirstName} {a.User.LastName}" : "Unknown",
                        Action = a.Action,
                        Module = a.Module,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        Status = a.Status,
                        Details = a.Details,
                        Timestamp = a.Timestamp,
                        IPAddress = a.IPAddress
                    })
                    .ToList();

                return auditLogs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving audit logs by module: {ex.Message}");
                return new List<AuditLogViewModel>();
            }
        }

        public async Task<IEnumerable<AuditLogViewModel>> GetAuditLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var logs = await _auditLogRepository.GetLogsByDateRangeAsync(startDate, endDate);
                var auditLogs = logs
                    .Select(a => new AuditLogViewModel
                    {
                        Audit_Id = a.Audit_Id,
                        User_Id = a.User_Id,
                        UserName = a.User != null ? $"{a.User.FirstName} {a.User.LastName}" : "Unknown",
                        Action = a.Action,
                        Module = a.Module,
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        Status = a.Status,
                        Details = a.Details,
                        Timestamp = a.Timestamp,
                        IPAddress = a.IPAddress
                    })
                    .ToList();

                return auditLogs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving audit logs by date range: {ex.Message}");
                return new List<AuditLogViewModel>();
            }
        }
    }
}
