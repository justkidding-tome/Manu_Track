using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductItemRepository : Repository<ProductItem>, IProductItemRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductItemRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductItem>> GetByCategoryAsync(string category)
        {
            return await _context.ProductItems
                .Where(pi => pi.Category == category)
                .ToListAsync();
        }

        public async Task<ProductItem> GetByNameAsync(string productName)
        {
            return await _context.ProductItems
                .FirstOrDefaultAsync(pi => pi.ProdName == productName);
        }
    }
}
