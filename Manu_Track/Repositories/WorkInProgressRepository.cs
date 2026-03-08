using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class WorkInProgressRepository : Repository<WorkInProgress>, IWorkInProgressRepository
    {
        private readonly ApplicationDBContext _context;

        public WorkInProgressRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<WorkInProgress> GetByProductOrderAsync(int prodOrderId)
        {
            return await _context.WorkInProgress
                .Where(w => w.ProdOrder_Id == prodOrderId && w.CompletedDate == null)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<WorkInProgress>> GetInProgressAsync()
        {
            return await _context.WorkInProgress
                .Where(w => w.CompletedDate == null)
                .ToListAsync();
        }

        public async Task<int> GetTotalWIPQuantityAsync()
        {
            var wipRecords = await _context.WorkInProgress
                .Where(w => w.CompletedDate == null)
                .ToListAsync();
            return wipRecords.Sum(w => w.QuantityInProgress);
        }
    }
}
