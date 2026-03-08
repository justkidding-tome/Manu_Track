using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IAuditLogRepository : IRepository<AuditLog>
    {
        Task<IEnumerable<AuditLog>> GetLogsByUserAsync(int userId);
        Task<IEnumerable<AuditLog>> GetLogsByActionAsync(string action);
        Task<IEnumerable<AuditLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
