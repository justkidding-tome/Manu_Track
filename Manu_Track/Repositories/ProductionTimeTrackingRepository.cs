using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductionTimeTrackingRepository : Repository<ProductionTimeTracking>, IProductionTimeTrackingRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductionTimeTrackingRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductionTimeTracking>> GetByProductOrderAsync(int prodOrderId)
        {
            return await _context.ProductionTimeTrackings
                .Where(t => t.ProdOrder_Id == prodOrderId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductionTimeTracking>> GetDelayedStagesAsync()
        {
            return await _context.ProductionTimeTrackings
                .Where(t => t.VariancePercentage > 0)
                .ToListAsync();
        }

        public async Task<ProductionTimeTracking> GetByStageAsync(int prodOrderId, string stage)
        {
            return await _context.ProductionTimeTrackings
                .Where(t => t.ProdOrder_Id == prodOrderId && t.Stage == stage)
                .FirstOrDefaultAsync();
        }
    }
}
