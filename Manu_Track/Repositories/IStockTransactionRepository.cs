using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IStockTransactionRepository : IRepository<StockTransaction>
    {
        Task<IEnumerable<StockTransaction>> GetByInventoryAsync(int inventoryId);
        Task<IEnumerable<StockTransaction>> GetByUserAsync(int userId);
        Task<IEnumerable<StockTransaction>> GetByTransactionTypeAsync(string transactionType);
    }
}
