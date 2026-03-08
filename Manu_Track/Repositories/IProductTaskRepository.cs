using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductTaskRepository : IRepository<ProductTask>
    {
        Task<IEnumerable<ProductTask>> GetByProductOrderAsync(int productOrderId);
        Task<IEnumerable<ProductTask>> GetByUserAsync(int userId);
        Task<IEnumerable<ProductTask>> GetPendingTasksAsync();
    }
}
