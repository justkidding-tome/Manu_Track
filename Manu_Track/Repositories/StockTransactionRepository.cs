using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class StockTransactionRepository : Repository<StockTransaction>, IStockTransactionRepository
    {
        private readonly ApplicationDBContext _context;

        public StockTransactionRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StockTransaction>> GetByInventoryAsync(int inventoryId)
        {
            return await _context.StockTransactions
                .Where(st => st.Inventory_Id == inventoryId)
                .Include(st => st.User)
                .OrderByDescending(st => st.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockTransaction>> GetByUserAsync(int userId)
        {
            return await _context.StockTransactions
                .Where(st => st.User_Id == userId)
                .Include(st => st.Inventory)
                .OrderByDescending(st => st.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockTransaction>> GetByTransactionTypeAsync(string transactionType)
        {
            return await _context.StockTransactions
                .Where(st => st.TransactionType == transactionType)
                .OrderByDescending(st => st.TransactionDate)
                .ToListAsync();
        }
    }
}
