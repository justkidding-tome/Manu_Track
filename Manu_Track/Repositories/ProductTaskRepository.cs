using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductTaskRepository : Repository<ProductTask>, IProductTaskRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductTaskRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductTask>> GetByProductOrderAsync(int productOrderId)
        {
            return await _context.ProductTasks
                .Where(pt => pt.ProductOrder_Id == productOrderId)
                .Include(pt => pt.User)
                .OrderByDescending(pt => pt.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductTask>> GetByUserAsync(int userId)
        {
            return await _context.ProductTasks
                .Where(pt => pt.User_Id == userId)
                .Include(pt => pt.ProductOrder)
                .OrderByDescending(pt => pt.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductTask>> GetPendingTasksAsync()
        {
            return await _context.ProductTasks
                .Where(pt => pt.Status == "Pending" || pt.Status == "In Progress")
                .Include(pt => pt.User)
                .OrderByDescending(pt => pt.CreatedAt)
                .ToListAsync();
        }
    }
}
