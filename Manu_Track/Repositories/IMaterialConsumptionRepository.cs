using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IMaterialConsumptionRepository : IRepository<MaterialConsumption>
    {
        Task<List<MaterialConsumption>> GetByProductOrderAsync(int productOrderId);
        Task<List<MaterialConsumption>> GetByInventoryAsync(int inventoryId);
        Task<List<MaterialConsumption>> GetAllWithDetailsAsync();
        Task<decimal> GetTotalConsumptionByProductOrderAsync(int productOrderId, int inventoryId);
    }
}
