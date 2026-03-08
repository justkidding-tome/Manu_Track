using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductionStatusRepository : IRepository<ProductionStatus>
    {
        Task<List<ProductionStatus>> GetByProductOrderAsync(int productOrderId);
        Task<ProductionStatus> GetLatestByProductOrderAsync(int productOrderId);
        Task<List<ProductionStatus>> GetAllWithDetailsAsync();
    }
}
