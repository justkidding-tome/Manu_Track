using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductionCostTrackingRepository : Repository<ProductionCostTracking>, IProductionCostTrackingRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductionCostTrackingRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ProductionCostTracking> GetByProductOrderAsync(int prodOrderId)
        {
            return await _context.ProductionCostTrackings
                .Where(c => c.ProdOrder_Id == prodOrderId)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<ProductionCostTracking>> GetOverBudgetAsync()
        {
            return await _context.ProductionCostTrackings
                .Where(c => c.CostVariancePercentage > 0)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalActualCostAsync(int prodOrderId)
        {
            var record = await GetByProductOrderAsync(prodOrderId);
            return record?.TotalActualCost ?? 0;
        }

        public async Task<decimal> GetTotalBudgetedCostAsync(int prodOrderId)
        {
            var record = await GetByProductOrderAsync(prodOrderId);
            return record?.BudgetedCost ?? 0;
        }
    }
}
