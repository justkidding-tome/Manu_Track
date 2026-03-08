using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductionStageTransitionRepository : IRepository<ProductionStageTransition>
    {
        Task<IEnumerable<ProductionStageTransition>> GetByProductOrderAsync(int prodOrderId);
        Task<ProductionStageTransition> GetLatestTransitionAsync(int prodOrderId);
    }
}
