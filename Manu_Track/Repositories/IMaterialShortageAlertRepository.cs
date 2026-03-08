using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IMaterialShortageAlertRepository : IRepository<MaterialShortageAlert>
    {
        Task<IEnumerable<MaterialShortageAlert>> GetActiveAlertsAsync();
        Task<IEnumerable<MaterialShortageAlert>> GetUrgentAlertsAsync();
        Task<IEnumerable<MaterialShortageAlert>> GetByProductOrderAsync(int prodOrderId);
        Task<int> GetActiveAlertCountAsync();
    }
}
