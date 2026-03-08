using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class QCInspectionPointRepository : Repository<QCInspectionPoint>, IQCInspectionPointRepository
    {
        private readonly ApplicationDBContext _context;

        public QCInspectionPointRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<QCInspectionPoint>> GetByStageAsync(string stage)
        {
            return await _context.QCInspectionPoints
                .Where(i => i.Stage == stage && i.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<QCInspectionPoint>> GetActiveAsync()
        {
            return await _context.QCInspectionPoints
                .Where(i => i.IsActive)
                .ToListAsync();
        }
    }
}
