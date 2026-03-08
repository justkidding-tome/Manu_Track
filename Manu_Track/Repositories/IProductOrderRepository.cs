using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductOrderRepository : IRepository<ProductOrder>
    {
        Task<IEnumerable<ProductOrder>> GetPendingOrdersAsync();
        Task<IEnumerable<ProductOrder>> GetCompletedOrdersAsync();
        Task<ProductOrder> GetByOrderNumberAsync(string orderNumber);
        Task<IEnumerable<ProductOrder>> GetActiveOrdersAsync();
        Task<IEnumerable<ProductOrder>> GetArchivedOrdersAsync();
        Task<bool> ArchiveOrderAsync(int orderId);
        Task<bool> UnarchiveOrderAsync(int orderId);
    }
}
