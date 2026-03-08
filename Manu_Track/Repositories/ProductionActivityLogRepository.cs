using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductionActivityLogRepository : IProductionActivityLogRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductionActivityLogRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<ProductionActivityLog> AddAsync(ProductionActivityLog log)
        {
            await _context.ProductionActivityLogs.AddAsync(log);
            await _context.SaveChangesAsync();
            return log;
        }

        public async Task<ProductionActivityLog?> GetByIdAsync(int id)
        {
            return await _context.ProductionActivityLogs
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<ProductionActivityLog>> GetAllAsync()
        {
            return await _context.ProductionActivityLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<List<ProductionActivityLog>> GetRecentAsync(int count)
        {
            return await _context.ProductionActivityLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<ProductionActivityLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.ProductionActivityLogs
                .Include(l => l.User)
                .Where(l => l.Timestamp >= startDate && l.Timestamp <= endDate)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<List<ProductionActivityLog>> GetByCategoryAsync(string category)
        {
            return await _context.ProductionActivityLogs
                .Include(l => l.User)
                .Where(l => l.Category == category)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<List<ProductionActivityLog>> GetByReferenceAsync(string referenceId)
        {
            return await _context.ProductionActivityLogs
                .Include(l => l.User)
                .Where(l => l.ReferenceId == referenceId)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<List<ProductionActivityLog>> GetBySeverityAsync(string severity)
        {
            return await _context.ProductionActivityLogs
                .Include(l => l.User)
                .Where(l => l.Severity == severity)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<int> GetCountByDateAsync(DateTime date)
        {
            return await _context.ProductionActivityLogs
                .Where(l => l.Timestamp >= date)
                .CountAsync();
        }

        public async Task<int> GetCriticalCountByDateAsync(DateTime date)
        {
            return await _context.ProductionActivityLogs
                .Where(l => l.Timestamp >= date && l.Severity == "Critical")
                .CountAsync();
        }
    }
}
