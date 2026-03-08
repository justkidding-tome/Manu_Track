using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IQCInspectionPointRepository : IRepository<QCInspectionPoint>
    {
        Task<IEnumerable<QCInspectionPoint>> GetByStageAsync(string stage);
        Task<IEnumerable<QCInspectionPoint>> GetActiveAsync();
    }
}
