using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class QualityControlRepository : Repository<QualityControl>, IQualityControlRepository
    {
        private readonly ApplicationDBContext _context;

        public QualityControlRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<QualityControl>> GetByProductOrderAsync(int prodOrderId)
        {
            return await _context.QualityControls
                .Where(q => q.ProdOrder_Id == prodOrderId)
                .ToListAsync();
        }

        public async Task<IEnumerable<QualityControl>> GetFailedQCAsync()
        {
            return await _context.QualityControls
                .Where(q => !q.PassedQC)
                .ToListAsync();
        }

        public async Task<decimal> GetAverageDefectPercentageAsync(int prodOrderId)
        {
            var records = await _context.QualityControls
                .Where(q => q.ProdOrder_Id == prodOrderId)
                .ToListAsync();

            if (records.Count == 0) return 0;
            return Convert.ToDecimal(records.Average(q => q.DefectPercentage));
        }
    }
}
