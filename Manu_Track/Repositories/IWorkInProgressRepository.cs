using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IWorkInProgressRepository : IRepository<WorkInProgress>
    {
        Task<WorkInProgress> GetByProductOrderAsync(int prodOrderId);
        Task<IEnumerable<WorkInProgress>> GetInProgressAsync();
        Task<int> GetTotalWIPQuantityAsync();
    }
}
