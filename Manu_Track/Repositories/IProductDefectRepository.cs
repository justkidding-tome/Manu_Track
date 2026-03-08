using Manu_Track.Models;

namespace Manu_Track.Repositories
{
    public interface IProductDefectRepository : IRepository<ProductDefect>
    {
        Task<IEnumerable<ProductDefect>> GetByQCIdAsync(int qcId);
        Task<IEnumerable<ProductDefect>> GetByStatusAsync(string status);
        Task<IEnumerable<ProductDefect>> GetByCategoryAsync(string category);
        Task<int> GetOpenDefectsCountAsync();
    }
}
