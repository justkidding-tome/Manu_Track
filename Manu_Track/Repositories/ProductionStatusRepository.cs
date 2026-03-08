using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductionStatusRepository : Repository<ProductionStatus>, IProductionStatusRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductionStatusRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<ProductionStatus>> GetByProductOrderAsync(int productOrderId)
        {
            return await _context.ProductionStatuses
                .Where(ps => ps.ProductOrder_Id == productOrderId)
                .OrderByDescending(ps => ps.TransitionDate)
                .ToListAsync();
        }

        public async Task<ProductionStatus> GetLatestByProductOrderAsync(int productOrderId)
        {
            return await _context.ProductionStatuses
                .Where(ps => ps.ProductOrder_Id == productOrderId)
                .OrderByDescending(ps => ps.TransitionDate)
                .FirstOrDefaultAsync();
        }

        public async Task<List<ProductionStatus>> GetAllWithDetailsAsync()
        {
            return await _context.ProductionStatuses
                .Include(ps => ps.ProductOrder)
                .ToListAsync();
        }
    }
}
