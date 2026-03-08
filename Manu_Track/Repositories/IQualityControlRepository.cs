using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IQualityControlRepository : IRepository<QualityControl>
    {
        Task<IEnumerable<QualityControl>> GetByProductOrderAsync(int prodOrderId);
        Task<IEnumerable<QualityControl>> GetFailedQCAsync();
        Task<decimal> GetAverageDefectPercentageAsync(int prodOrderId);
    }
}
