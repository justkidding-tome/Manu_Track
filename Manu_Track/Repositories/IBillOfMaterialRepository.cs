using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IBillOfMaterialRepository : IRepository<BillOfMaterial>
    {
        Task<List<BillOfMaterial>> GetByProductItemAsync(int productItemId);
        Task<List<BillOfMaterial>> GetActiveByProductItemAsync(int productItemId);
        Task<List<BillOfMaterial>> GetByVersionAsync(int productItemId, string version);
        Task<BillOfMaterial> GetActiveVersionAsync(int productItemId, int rawMaterialId);
        Task<List<BillOfMaterial>> GetAllWithDetailsAsync();
        Task<BillOfMaterial> GetWithDetailsAsync(int id);
        Task<bool> DeleteByProductItemAsync(int productItemId);
        Task<bool> DeactivateVersionAsync(int productItemId, string version);
        Task<bool> ActivateVersionAsync(int bomId);
    }
}
