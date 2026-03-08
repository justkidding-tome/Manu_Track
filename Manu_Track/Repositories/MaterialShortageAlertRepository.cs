using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Repositories
{
    public class MaterialShortageAlertRepository : Repository<MaterialShortageAlert>, IMaterialShortageAlertRepository
    {
        private readonly ApplicationDBContext _context;

        public MaterialShortageAlertRepository(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MaterialShortageAlert>> GetActiveAlertsAsync()
        {
            return await _context.MaterialShortageAlerts
                .Where(a => a.AlertStatus == "Active")
                .ToListAsync();
        }

        public async Task<IEnumerable<MaterialShortageAlert>> GetUrgentAlertsAsync()
        {
            return await _context.MaterialShortageAlerts
                .Where(a => a.AlertStatus == "Active" && a.IsUrgent)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaterialShortageAlert>> GetByProductOrderAsync(int prodOrderId)
        {
            return await _context.MaterialShortageAlerts
                .Where(a => a.ProdOrder_Id == prodOrderId && a.AlertStatus == "Active")
                .ToListAsync();
        }

        public async Task<int> GetActiveAlertCountAsync()
        {
            return await _context.MaterialShortageAlerts
                .Where(a => a.AlertStatus == "Active")
                .CountAsync();
        }
    }
}
