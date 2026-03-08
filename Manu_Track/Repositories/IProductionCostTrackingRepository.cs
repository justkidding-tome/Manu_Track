using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductionCostTrackingRepository : IRepository<ProductionCostTracking>
    {
        Task<ProductionCostTracking> GetByProductOrderAsync(int prodOrderId);
        Task<IEnumerable<ProductionCostTracking>> GetOverBudgetAsync();
        Task<decimal> GetTotalActualCostAsync(int prodOrderId);
        Task<decimal> GetTotalBudgetedCostAsync(int prodOrderId);
    }
}
