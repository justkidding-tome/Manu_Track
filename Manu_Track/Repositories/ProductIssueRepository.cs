using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductIssueRepository : Repository<ProductIssue>, IProductIssueRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductIssueRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductIssue>> GetByProductOrderAsync(int productOrderId)
        {
            return await _context.ProductIssues
                .Where(pi => pi.ProductOrder_Id == productOrderId)
                .OrderByDescending(pi => pi.ReportedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductIssue>> GetOpenIssuesAsync()
        {
            return await _context.ProductIssues
                .Where(pi => pi.Status == "Open")
                .OrderByDescending(pi => pi.ReportedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductIssue>> GetResolvedIssuesAsync()
        {
            return await _context.ProductIssues
                .Where(pi => pi.Status == "Resolved")
                .OrderByDescending(pi => pi.ResolvedAt)
                .ToListAsync();
        }
    }
}
