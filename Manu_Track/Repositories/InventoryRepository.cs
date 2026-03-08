using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class InventoryRepository : Repository<Inventory>, IInventoryRepository
    {
        private readonly ApplicationDBContext _context;

        public InventoryRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Inventory>> GetLowStockAsync()
        {
            return await _context.Inventories
                .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                .Include(i => i.ProductItem)
                .ToListAsync();
        }

        public async Task<Inventory> GetByProductItemIdAsync(int productItemId)
        {
            return await _context.Inventories
                .FirstOrDefaultAsync(i => i.ProductItem_Id == productItemId);
        }

        public async Task<IEnumerable<Inventory>> GetByCategoryAsync(string category)
        {
            return await _context.Inventories
                .Where(i => i.Category == category)
                .Include(i => i.ProductItem)
                .ToListAsync();
        }
    }
}
