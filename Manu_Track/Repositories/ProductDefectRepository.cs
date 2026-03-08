using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class ProductDefectRepository : Repository<ProductDefect>, IProductDefectRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductDefectRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDefect>> GetByQCIdAsync(int qcId)
        {
            return await _context.ProductDefects
                .Where(d => d.QC_Id == qcId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductDefect>> GetByStatusAsync(string status)
        {
            return await _context.ProductDefects
                .Where(d => d.DefectStatus == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductDefect>> GetByCategoryAsync(string category)
        {
            return await _context.ProductDefects
                .Where(d => d.DefectCategory == category)
                .ToListAsync();
        }

        public async Task<int> GetOpenDefectsCountAsync()
        {
            return await _context.ProductDefects
                .Where(d => d.DefectStatus == "Open")
                .CountAsync();
        }
    }
}
