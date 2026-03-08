using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductionStageTransitionRepository : Repository<ProductionStageTransition>, IProductionStageTransitionRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductionStageTransitionRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductionStageTransition>> GetByProductOrderAsync(int prodOrderId)
        {
            return await _context.ProductionStageTransitions
                .Where(t => t.ProdOrder_Id == prodOrderId)
                .OrderByDescending(t => t.TransitionDate)
                .ToListAsync();
        }

        public async Task<ProductionStageTransition> GetLatestTransitionAsync(int prodOrderId)
        {
            return await _context.ProductionStageTransitions
                .Where(t => t.ProdOrder_Id == prodOrderId)
                .OrderByDescending(t => t.TransitionDate)
                .FirstOrDefaultAsync();
        }
    }
}
