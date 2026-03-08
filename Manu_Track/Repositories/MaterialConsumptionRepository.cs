using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class MaterialConsumptionRepository : Repository<MaterialConsumption>, IMaterialConsumptionRepository
    {
        private readonly ApplicationDBContext _context;

        public MaterialConsumptionRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<MaterialConsumption>> GetByProductOrderAsync(int productOrderId)
        {
            return await _context.MaterialConsumptions
                .Where(mc => mc.ProductOrder_Id == productOrderId)
                .Include(mc => mc.Inventory)
                .ThenInclude(i => i.ProductItem)
                .OrderByDescending(mc => mc.ConsumptionDate)
                .ToListAsync();
        }

        public async Task<List<MaterialConsumption>> GetByInventoryAsync(int inventoryId)
        {
            return await _context.MaterialConsumptions
                .Where(mc => mc.Inventory_Id == inventoryId)
                .Include(mc => mc.ProductOrder)
                .OrderByDescending(mc => mc.ConsumptionDate)
                .ToListAsync();
        }

        public async Task<List<MaterialConsumption>> GetAllWithDetailsAsync()
        {
            return await _context.MaterialConsumptions
                .Include(mc => mc.ProductOrder)
                .Include(mc => mc.Inventory)
                .ThenInclude(i => i.ProductItem)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalConsumptionByProductOrderAsync(int productOrderId, int inventoryId)
        {
            return await _context.MaterialConsumptions
                .Where(mc => mc.ProductOrder_Id == productOrderId && mc.Inventory_Id == inventoryId)
                .SumAsync(mc => mc.QuantityConsumed);
        }
    }
}
