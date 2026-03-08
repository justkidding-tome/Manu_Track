using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductionTimeTrackingRepository : IRepository<ProductionTimeTracking>
    {
        Task<IEnumerable<ProductionTimeTracking>> GetByProductOrderAsync(int prodOrderId);
        Task<IEnumerable<ProductionTimeTracking>> GetDelayedStagesAsync();
        Task<ProductionTimeTracking> GetByStageAsync(int prodOrderId, string stage);
    }
}
