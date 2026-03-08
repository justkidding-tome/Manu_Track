using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductionActivityLogRepository
    {
        Task<ProductionActivityLog> AddAsync(ProductionActivityLog log);
        Task<ProductionActivityLog?> GetByIdAsync(int id);
        Task<List<ProductionActivityLog>> GetAllAsync();
        Task<List<ProductionActivityLog>> GetRecentAsync(int count);
        Task<List<ProductionActivityLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<ProductionActivityLog>> GetByCategoryAsync(string category);
        Task<List<ProductionActivityLog>> GetByReferenceAsync(string referenceId);
        Task<List<ProductionActivityLog>> GetBySeverityAsync(string severity);
        Task<int> GetCountByDateAsync(DateTime date);
        Task<int> GetCriticalCountByDateAsync(DateTime date);
    }
}
