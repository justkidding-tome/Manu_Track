using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductOrderRepository : Repository<ProductOrder>, IProductOrderRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductOrderRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductOrder>> GetPendingOrdersAsync()
        {
            return await _context.ProductOrders
                .Where(po => po.CompletedAt == null)
                .OrderByDescending(po => po.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductOrder>> GetCompletedOrdersAsync()
        {
            return await _context.ProductOrders
                .Where(po => po.CompletedAt != null)
                .OrderByDescending(po => po.CompletedAt)
                .ToListAsync();
        }

        public async Task<ProductOrder> GetByOrderNumberAsync(string orderNumber)
        {
            return await _context.ProductOrders
                .FirstOrDefaultAsync(po => po.OrderNumber == orderNumber);
        }

        public async Task<IEnumerable<ProductOrder>> GetActiveOrdersAsync()
        {
            return await _context.ProductOrders
                .Where(po => !po.IsArchived)
                .OrderByDescending(po => po.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductOrder>> GetArchivedOrdersAsync()
        {
            return await _context.ProductOrders
                .Where(po => po.IsArchived)
                .OrderByDescending(po => po.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ArchiveOrderAsync(int orderId)
        {
            var order = await _context.ProductOrders.FindAsync(orderId);
            if (order == null)
                return false;

            order.IsArchived = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnarchiveOrderAsync(int orderId)
        {
            var order = await _context.ProductOrders.FindAsync(orderId);
            if (order == null)
                return false;

            order.IsArchived = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
