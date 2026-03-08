using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IInventoryRepository : IRepository<Inventory>
    {
        Task<IEnumerable<Inventory>> GetLowStockAsync();
        Task<Inventory> GetByProductItemIdAsync(int productItemId);
        Task<IEnumerable<Inventory>> GetByCategoryAsync(string category);
    }
}
